import fs from 'node:fs';
import path from 'node:path';
import { fileURLToPath } from 'node:url';
import { execFile, spawn } from 'node:child_process';
import { McpServer } from '@modelcontextprotocol/sdk/server/mcp.js';
import { StdioServerTransport } from '@modelcontextprotocol/sdk/server/stdio.js';
import { z } from 'zod';

const __filename = fileURLToPath(import.meta.url);
const __dirname = path.dirname(__filename);
const PLUGIN_ROOT = path.resolve(__dirname, '..', '..');
const NATIVE_EXE = path.join(PLUGIN_ROOT, 'bin', 'AgyScreenshot.exe');
const APP_HTML_PATH = process.env.AGY_SCREENSHOT_APP_HTML || path.join(PLUGIN_ROOT, 'dist', 'app', 'index.html');
const APP_URI = 'ui://agy-screenshot/app.html';

function resolveDataDir() {
  for (const arg of process.argv.slice(2)) {
    if (arg.startsWith('--data-dir=')) {
      const v = arg.slice('--data-dir='.length).trim();
      if (v) return path.resolve(v);
    }
  }
  return path.join(PLUGIN_ROOT, 'data');
}

const DATA_DIR = resolveDataDir();
const CAPTURES_DIR = path.join(DATA_DIR, 'captures');
const THUMBS_DIR = path.join(CAPTURES_DIR, '.thumbs');
const SETTINGS_PATH = path.join(DATA_DIR, 'settings.json');
const PID_PATH = path.join(DATA_DIR, 'daemon.pid');

function ensureDirs() {
  fs.mkdirSync(CAPTURES_DIR, { recursive: true });
  fs.mkdirSync(THUMBS_DIR, { recursive: true });
}

function loadSettings() {
  ensureDirs();
  const defaults = {
    hotkey: 'Ctrl+Alt+A',
    autoStartDaemon: true,
    hideWindow: false,
    autoPaste: true,
    showComposerButton: true,
    dockOffsetX: 0,
    dockOffsetY: 0,
  };
  try {
    if (fs.existsSync(SETTINGS_PATH)) {
      const parsed = JSON.parse(fs.readFileSync(SETTINGS_PATH, 'utf8'));
      return {
        hotkey: typeof parsed.hotkey === 'string' && parsed.hotkey.trim() ? parsed.hotkey.trim() : defaults.hotkey,
        autoStartDaemon: typeof parsed.autoStartDaemon === 'boolean' ? parsed.autoStartDaemon : defaults.autoStartDaemon,
        hideWindow: typeof parsed.hideWindow === 'boolean' ? parsed.hideWindow : defaults.hideWindow,
        autoPaste: typeof parsed.autoPaste === 'boolean' ? parsed.autoPaste : defaults.autoPaste,
        showComposerButton: typeof parsed.showComposerButton === 'boolean' ? parsed.showComposerButton : defaults.showComposerButton,
        dockOffsetX: typeof parsed.dockOffsetX === 'number' ? parsed.dockOffsetX : defaults.dockOffsetX,
        dockOffsetY: typeof parsed.dockOffsetY === 'number' ? parsed.dockOffsetY : defaults.dockOffsetY,
      };
    }
  } catch {
    // ignore parse failure
  }
  fs.writeFileSync(SETTINGS_PATH, JSON.stringify(defaults, null, 2), 'utf8');
  return defaults;
}

function saveSettings(next) {
  ensureDirs();
  fs.writeFileSync(SETTINGS_PATH, JSON.stringify(next, null, 2), 'utf8');
  return next;
}

function isPidAlive(pid) {
  if (!pid || !Number.isInteger(pid) || pid <= 0) return false;
  try {
    process.kill(pid, 0);
    return true;
  } catch {
    return false;
  }
}

function readDaemonPid() {
  try {
    if (!fs.existsSync(PID_PATH)) return null;
    const raw = fs.readFileSync(PID_PATH, 'utf8').trim();
    const pid = Number.parseInt(raw, 10);
    return Number.isInteger(pid) ? pid : null;
  } catch {
    return null;
  }
}

function isDaemonRunning() {
  const pid = readDaemonPid();
  if (pid && isPidAlive(pid)) return { running: true, pid };
  return { running: false, pid: null };
}

function startDaemon(hotkey) {
  ensureDirs();
  if (!fs.existsSync(NATIVE_EXE)) {
    return { running: false, pid: null, error: 'AgyScreenshot.exe 不存在' };
  }
  const current = isDaemonRunning();
  if (current.running) {
    return current;
  }
  const child = spawn(
    NATIVE_EXE,
    ['--daemon', '--output', CAPTURES_DIR, '--config', SETTINGS_PATH, '--hotkey', hotkey],
    {
      detached: true,
      stdio: 'ignore',
      windowsHide: true,
    }
  );
  child.unref();
  if (child.pid) {
    try {
      fs.writeFileSync(PID_PATH, String(child.pid), 'utf8');
    } catch {
      // ignore
    }
  }
  return { running: Boolean(child.pid), pid: child.pid || null };
}

function stopDaemon() {
  const { running, pid } = isDaemonRunning();
  if (running && pid) {
    try {
      process.kill(pid);
    } catch {
      // ignore
    }
  }
  try {
    if (fs.existsSync(PID_PATH)) fs.unlinkSync(PID_PATH);
  } catch {
    // ignore
  }
  return { running: false, pid: null };
}

function runNativeCapture(mode, delayMs, hideWindow, autoPaste) {
  ensureDirs();
  return new Promise((resolve) => {
    if (!fs.existsSync(NATIVE_EXE)) {
      resolve({ status: 'error', message: 'AgyScreenshot.exe 未找到' });
      return;
    }
    const args = [mode === 'fullscreen' ? '--fullscreen' : '--capture', '--output', CAPTURES_DIR];
    if (delayMs > 0) {
      args.push('--delay', String(delayMs));
    }
    if (hideWindow) {
      args.push('--hide-window');
    }
    if (autoPaste) {
      args.push('--auto-paste');
    }
    execFile(
      NATIVE_EXE,
      args,
      { windowsHide: true, maxBuffer: 1024 * 1024, timeout: 10 * 60 * 1000 },
      (err, stdout) => {
        const line = (stdout || '').trim().split(/\r?\n/).pop() || '';
        if (line) {
          try {
            resolve(JSON.parse(line));
            return;
          } catch {
            // fall through
          }
        }
        if (err) {
          resolve({ status: 'error', message: err.message });
          return;
        }
        resolve({ status: 'cancelled' });
      }
    );
  });
}

function runNativeCopy(filePath, pasteToInput = false) {
  return new Promise((resolve) => {
    const flag = pasteToInput ? '--paste-file' : '--copy';
    execFile(NATIVE_EXE, [flag, filePath], { windowsHide: true, timeout: 15000 }, (err, stdout) => {
      if (err) {
        resolve({ ok: false, error: err.message });
        return;
      }
      try {
        const parsed = JSON.parse((stdout || '').trim());
        resolve({ ok: parsed.status === 'ok', pastedToInput: Boolean(parsed.pastedToInput) });
      } catch {
        resolve({ ok: true, pastedToInput: false });
      }
    });
  });
}

function runNativePin(filePath) {
  if (!fs.existsSync(filePath)) return false;
  const child = spawn(NATIVE_EXE, ['--pin', filePath], {
    detached: true,
    stdio: 'ignore',
    windowsHide: true,
  });
  child.unref();
  return true;
}

function readPngDimensions(filePath) {
  try {
    const fd = fs.openSync(filePath, 'r');
    const buf = Buffer.alloc(24);
    fs.readSync(fd, buf, 0, 24, 0);
    fs.closeSync(fd);
    if (buf[0] === 0x89 && buf[1] === 0x50 && buf[2] === 0x4e && buf[3] === 0x47) {
      return {
        width: buf.readUInt32BE(16),
        height: buf.readUInt32BE(20),
      };
    }
  } catch {
    // ignore
  }
  return { width: 0, height: 0 };
}

function listCaptures(limit = 24) {
  ensureDirs();
  let files = [];
  try {
    files = fs
      .readdirSync(CAPTURES_DIR)
      .filter((f) => /\.(png|jpg|jpeg)$/i.test(f))
      .map((name) => {
        const fullPath = path.join(CAPTURES_DIR, name);
        const stat = fs.statSync(fullPath);
        return { name, fullPath, mtimeMs: stat.mtimeMs, sizeBytes: stat.size };
      })
      .sort((a, b) => b.mtimeMs - a.mtimeMs)
      .slice(0, limit);
  } catch {
    return [];
  }

  return files.map((f) => {
    const dims = f.name.toLowerCase().endsWith('.png') ? readPngDimensions(f.fullPath) : { width: 0, height: 0 };
    const thumbPath = path.join(THUMBS_DIR, f.name.replace(/\.[^.]+$/, '.jpg'));
    let thumbDataUrl = '';
    try {
      if (fs.existsSync(thumbPath)) {
        const b64 = fs.readFileSync(thumbPath).toString('base64');
        thumbDataUrl = `data:image/jpeg;base64,${b64}`;
      } else if (f.sizeBytes <= 180 * 1024) {
        const b64 = fs.readFileSync(f.fullPath).toString('base64');
        thumbDataUrl = `data:image/png;base64,${b64}`;
      }
    } catch {
      // ignore
    }
    return {
      fileName: f.name,
      path: f.fullPath,
      width: dims.width,
      height: dims.height,
      sizeBytes: f.sizeBytes,
      mtimeMs: f.mtimeMs,
      thumbDataUrl,
    };
  });
}

function getSafeCapturePath(fileName) {
  if (!fileName || fileName.includes('/') || fileName.includes('\\') || fileName.includes('..')) {
    return null;
  }
  const resolved = path.resolve(CAPTURES_DIR, fileName);
  if (!resolved.startsWith(path.resolve(CAPTURES_DIR))) return null;
  return resolved;
}

function buildStatePayload(extra = {}) {
  const settings = loadSettings();
  const daemon = isDaemonRunning();
  const captures = listCaptures(20);
  return {
    settings,
    daemon,
    capturesDir: CAPTURES_DIR,
    captures,
    ...extra,
  };
}

// Auto-start hotkey daemon on server boot if configured
const bootSettings = loadSettings();
if (bootSettings.autoStartDaemon) {
  try {
    startDaemon(bootSettings.hotkey);
  } catch {
    // non-fatal
  }
}

const server = new McpServer({
  name: 'agy-screenshot-server',
  version: '1.0.0',
});

// UI Resource for Antigravity MCP App
server.registerResource(
  'screenshot_app_ui',
  APP_URI,
  {
    title: '反重力截图助手',
    description: 'Interactive screenshot toolbar, hotkey manager, and capture history panel.',
    mimeType: 'text/html;profile=mcp-app',
    _meta: {
      ui: {
        prefersBorder: false,
      },
    },
  },
  async () => {
    let html = '<!doctype html><html><body><p>App UI bundle not built yet.</p></body></html>';
    try {
      html = fs.readFileSync(APP_HTML_PATH, 'utf8');
    } catch (err) {
      html = `<!doctype html><html><body><pre>Failed to load app UI: ${String(err)}</pre></body></html>`;
    }
    return {
      contents: [
        {
          uri: APP_URI,
          mimeType: 'text/html;profile=mcp-app',
          text: html,
        },
      ],
    };
  }
);

// 1. Open interactive screenshot panel (aux_pane + global sidebar + inline)
server.registerTool(
  'open_screenshot_panel',
  {
    title: '反重力截图助手',
    description:
      '打开反重力截图助手面板：可一键触发区域/隐藏窗口/延时/全屏截图、配置全局快捷键（默认 Ctrl+Alt+A）、控制对话框下侧截图按钮、管理历史截图、钉图到桌面并一键放入输入框。',
    inputSchema: {},
    _meta: {
      ui: { resourceUri: APP_URI },
      'com.google.antigravity/ui': {
        entrypoints: [
          { type: 'aux_pane', title: '反重力截图助手' },
          { type: 'global', title: '反重力截图助手' },
        ],
      },
    },
  },
  async () => {
    const state = buildStatePayload();
    return {
      content: [
        {
          type: 'text',
          text: `已打开反重力截图助手面板。全局快捷键守护：${state.daemon.running ? `运行中 (${state.settings.hotkey})` : '未启动'}；历史截图共 ${state.captures.length} 张。`,
        },
      ],
      structuredContent: state,
    };
  }
);

// 2. Capture screen immediately (usable by both Model and App)
server.registerTool(
  'capture_screen',
  {
    title: '立即截图',
    description:
      '立即唤起 QQ 风格原生桌面截图工具（支持隐藏反重力窗口截图、智能窗口吸附、放大镜取色、矩形/椭圆/箭头/画笔/荧光笔/马赛克/文字/序号标注、撤销重做、桌面贴图），完成后自动复制到剪贴板并保存 PNG 返回路径。',
    inputSchema: {
      mode: z.enum(['region', 'fullscreen']).optional().describe('截图模式：region（默认，QQ 交互式框选标注）或 fullscreen（全屏直截）'),
      delayMs: z.number().int().min(0).max(10000).optional().describe('延时截图毫秒数（如 3000 表示延时 3 秒）'),
      hideWindow: z.boolean().optional().describe('截图前是否先隐藏反重力窗口（类似 QQ 隐藏当前窗口截图），默认沿用面板设置'),
      autoPaste: z.boolean().optional().describe('截图完成后是否自动粘贴进反重力输入框（不发送），默认沿用面板设置'),
    },
  },
  async (args) => {
    const settings = loadSettings();
    const mode = args?.mode === 'fullscreen' ? 'fullscreen' : 'region';
    const delayMs = typeof args?.delayMs === 'number' ? args.delayMs : 0;
    const hideWindow = typeof args?.hideWindow === 'boolean' ? args.hideWindow : settings.hideWindow;
    const autoPaste = typeof args?.autoPaste === 'boolean' ? args.autoPaste : settings.autoPaste;
    const result = await runNativeCapture(mode, delayMs, hideWindow, autoPaste);

    if (result.status !== 'ok') {
      const msg = result.status === 'cancelled' ? '用户已取消本次截图。' : `截图失败：${result.message || '未知错误'}`;
      return {
        content: [{ type: 'text', text: msg }],
        structuredContent: { result, state: buildStatePayload() },
      };
    }

    const actionText =
      result.action === 'pinned'
        ? '已贴图置顶到桌面并复制到剪贴板'
        : result.action === 'saved'
          ? '已另存为图片并复制到剪贴板'
          : '已完成截图并复制到剪贴板';

    return {
      content: [
        {
          type: 'text',
          text: `${actionText}。\n文件路径: ${result.path}\n尺寸: ${result.width}x${result.height}\n如需分析截图内容，可直接读取该图片文件。`,
        },
      ],
      structuredContent: {
        result,
        state: buildStatePayload(),
      },
    };
  }
);

// App-only tools
const APP_ONLY = { ui: { visibility: ['app'] } };

server.registerTool(
  'app_get_state',
  {
    title: '刷新截图面板状态',
    description: '获取最新截图历史列表、全局快捷键配置与守护进程状态。',
    inputSchema: {},
    _meta: APP_ONLY,
  },
  async () => {
    const state = buildStatePayload();
    return {
      content: [{ type: 'text', text: 'ok' }],
      structuredContent: state,
    };
  }
);

server.registerTool(
  'app_copy_capture',
  {
    title: '复制历史截图到剪贴板',
    description: '将指定历史截图重新复制到系统剪贴板。',
    inputSchema: { fileName: z.string() },
    _meta: APP_ONLY,
  },
  async ({ fileName }) => {
    const target = getSafeCapturePath(fileName);
    if (!target || !fs.existsSync(target)) {
      return { content: [{ type: 'text', text: '文件不存在' }], isError: true };
    }
    const res = await runNativeCopy(target);
    return {
      content: [{ type: 'text', text: res.ok ? '已复制到剪贴板' : '复制失败' }],
      structuredContent: { ok: res.ok, fileName },
    };
  }
);

server.registerTool(
  'app_paste_capture',
  {
    title: '将历史截图放入输入框（不发送）',
    description: '将指定历史截图复制到剪贴板并自动粘贴到反重力对话框（不自动发送）。',
    inputSchema: { fileName: z.string() },
    _meta: APP_ONLY,
  },
  async ({ fileName }) => {
    const target = getSafeCapturePath(fileName);
    if (!target || !fs.existsSync(target)) {
      return { content: [{ type: 'text', text: '文件不存在' }], isError: true };
    }
    const res = await runNativeCopy(target, true);
    return {
      content: [{ type: 'text', text: res.ok ? '已放入输入框（未发送）' : '操作失败' }],
      structuredContent: { ok: res.ok, pastedToInput: res.pastedToInput, fileName },
    };
  }
);

server.registerTool(
  'app_pin_capture',
  {
    title: '贴图到桌面',
    description: '将历史截图作为置顶悬浮窗口钉在桌面上。',
    inputSchema: { fileName: z.string() },
    _meta: APP_ONLY,
  },
  async ({ fileName }) => {
    const target = getSafeCapturePath(fileName);
    if (!target || !fs.existsSync(target)) {
      return { content: [{ type: 'text', text: '文件不存在' }], isError: true };
    }
    const ok = runNativePin(target);
    return {
      content: [{ type: 'text', text: ok ? '已贴图到桌面' : '贴图失败' }],
      structuredContent: { ok, fileName },
    };
  }
);

server.registerTool(
  'app_delete_capture',
  {
    title: '删除历史截图',
    description: '删除指定的历史截图及其缩略图。',
    inputSchema: { fileName: z.string() },
    _meta: APP_ONLY,
  },
  async ({ fileName }) => {
    const target = getSafeCapturePath(fileName);
    if (target && fs.existsSync(target)) {
      try { fs.unlinkSync(target); } catch { /* ignore */ }
      const thumb = path.join(THUMBS_DIR, fileName.replace(/\.[^.]+$/, '.jpg'));
      if (fs.existsSync(thumb)) {
        try { fs.unlinkSync(thumb); } catch { /* ignore */ }
      }
    }
    return {
      content: [{ type: 'text', text: 'deleted' }],
      structuredContent: buildStatePayload(),
    };
  }
);

server.registerTool(
  'app_open_folder',
  {
    title: '打开截图文件夹',
    description: '在资源管理器中打开截图保存目录。',
    inputSchema: {},
    _meta: APP_ONLY,
  },
  async () => {
    ensureDirs();
    const child = spawn('explorer.exe', [CAPTURES_DIR], { detached: true, stdio: 'ignore' });
    child.unref();
    return {
      content: [{ type: 'text', text: CAPTURES_DIR }],
      structuredContent: { ok: true, path: CAPTURES_DIR },
    };
  }
);

server.registerTool(
  'app_configure_daemon',
  {
    title: '配置全局快捷键与截图选项',
    description: '启用/停用全局快捷键守护进程、更新快捷键组合、隐藏窗口截图、自动粘贴入框与对话框下侧截图按钮开关。',
    inputSchema: {
      enabled: z.boolean().optional(),
      hotkey: z.string().optional(),
      hideWindow: z.boolean().optional(),
      autoPaste: z.boolean().optional(),
      showComposerButton: z.boolean().optional(),
    },
    _meta: APP_ONLY,
  },
  async ({ enabled, hotkey, hideWindow, autoPaste, showComposerButton }) => {
    const prev = loadSettings();
    const next = {
      ...prev,
      hotkey: hotkey && hotkey.trim() ? hotkey.trim() : prev.hotkey,
      autoStartDaemon: typeof enabled === 'boolean' ? enabled : prev.autoStartDaemon,
      hideWindow: typeof hideWindow === 'boolean' ? hideWindow : prev.hideWindow,
      autoPaste: typeof autoPaste === 'boolean' ? autoPaste : prev.autoPaste,
      showComposerButton: typeof showComposerButton === 'boolean' ? showComposerButton : prev.showComposerButton,
    };
    saveSettings(next);

    if (next.autoStartDaemon) {
      // Restart daemon if hotkey changed so new hotkey registers immediately
      if (hotkey && hotkey.trim() && hotkey.trim() !== prev.hotkey) {
        stopDaemon();
      }
      startDaemon(next.hotkey);
    } else {
      stopDaemon();
    }

    return {
      content: [{ type: 'text', text: 'updated' }],
      structuredContent: buildStatePayload(),
    };
  }
);

const transport = new StdioServerTransport();
await server.connect(transport);
