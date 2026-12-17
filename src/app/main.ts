import {
  App,
  applyDocumentTheme,
  applyHostStyleVariables,
} from '@modelcontextprotocol/ext-apps';

interface CaptureItem {
  fileName: string;
  path: string;
  width: number;
  height: number;
  sizeBytes: number;
  mtimeMs: number;
  thumbDataUrl: string;
}

interface PanelState {
  settings: {
    hotkey: string;
    autoStartDaemon: boolean;
    hideWindow: boolean;
    autoPaste: boolean;
    showComposerButton: boolean;
  };
  daemon: { running: boolean; pid: number | null };
  capturesDir: string;
  captures: CaptureItem[];
}

const PRESETS = ['Ctrl+Alt+A', 'Alt+A', 'Alt+Q', 'Ctrl+Shift+A', 'F1'];

const app = new App({ name: 'agy-screenshot', version: '1.0.0' }, {});
let currentState: PanelState | null = null;
let busy = false;
let toastTimer: number | null = null;

const $ = <T extends HTMLElement>(id: string) => document.getElementById(id) as T;

function showToast(msg: string) {
  const el = $('toast');
  el.textContent = msg;
  el.classList.add('show');
  if (toastTimer !== null) window.clearTimeout(toastTimer);
  toastTimer = window.setTimeout(() => el.classList.remove('show'), 2200);
}

function formatTime(ms: number): string {
  const d = new Date(ms);
  const pad = (n: number) => String(n).padStart(2, '0');
  return `${pad(d.getMonth() + 1)}-${pad(d.getDate())} ${pad(d.getHours())}:${pad(d.getMinutes())}:${pad(d.getSeconds())}`;
}

function setBusy(v: boolean) {
  busy = v;
  ($('btnRegion') as HTMLButtonElement).disabled = v;
  ($('btnHideRegion') as HTMLButtonElement).disabled = v;
  ($('btnDelay') as HTMLButtonElement).disabled = v;
  ($('btnFull') as HTMLButtonElement).disabled = v;
}

function renderState(state: PanelState) {
  currentState = state;
  const { settings, daemon, captures } = state;

  $('daemonDot').className = daemon.running ? 'dot on' : 'dot';
  $('daemonLabel').textContent = daemon.running ? `监听中 · ${settings.hotkey}` : '守护已停止';
  $('hotkeyBadge').textContent = settings.hotkey;
  ($('chkDaemon') as HTMLInputElement).checked = settings.autoStartDaemon;
  ($('chkHideWindow') as HTMLInputElement).checked = Boolean(settings.hideWindow);
  ($('chkAutoPaste') as HTMLInputElement).checked = settings.autoPaste !== false;
  ($('chkComposerBtn') as HTMLInputElement).checked = settings.showComposerButton !== false;
  ($('inputHotkey') as HTMLInputElement).value = settings.hotkey;
  $('shotCount').textContent = String(captures.length);

  // Preset chips
  const chips = $('hotkeyChips');
  chips.innerHTML = '';
  for (const preset of PRESETS) {
    const chip = document.createElement('button');
    chip.className = 'chip' + (preset.toLowerCase() === settings.hotkey.toLowerCase() ? ' active' : '');
    chip.textContent = preset;
    chip.onclick = () => configureDaemon(true, preset);
    chips.appendChild(chip);
  }

  // Host capabilities check
  const caps = app.getHostCapabilities() as Record<string, unknown> | undefined;
  const canContext = Boolean(caps?.updateModelContext);

  const wrap = $('galleryWrap');
  wrap.innerHTML = '';
  if (!captures.length) {
    wrap.innerHTML = `<div class="empty">还没有截图记录<br/>点击上方「区域截图」或随时按下 <b>${settings.hotkey}</b> 开始截图</div>`;
    return;
  }

  const grid = document.createElement('div');
  grid.className = 'gallery';

  for (const item of captures) {
    const card = document.createElement('div');
    card.className = 'shot-card';

    const thumbWrap = document.createElement('div');
    thumbWrap.className = 'shot-thumb-wrap';
    thumbWrap.title = '点击复制到剪贴板';
    thumbWrap.onclick = () => copyCapture(item.fileName);

    if (item.thumbDataUrl) {
      const img = document.createElement('img');
      img.className = 'shot-thumb';
      img.src = item.thumbDataUrl;
      img.alt = item.fileName;
      thumbWrap.appendChild(img);
    } else {
      thumbWrap.textContent = '🖼️ ' + item.fileName;
    }

    const meta = document.createElement('div');
    meta.className = 'shot-meta';
    const dimText = item.width && item.height ? `${item.width}×${item.height}` : `${Math.round(item.sizeBytes / 1024)}KB`;
    meta.innerHTML = `<span>${dimText}</span><span>${formatTime(item.mtimeMs)}</span>`;

    const btns = document.createElement('div');
    btns.className = 'shot-btns';

    const insertBtn = document.createElement('button');
    insertBtn.className = 'shot-btn ask';
    insertBtn.textContent = '📥 放入输入框';
    insertBtn.title = '先放入对话框输入框，不立刻发送';
    insertBtn.onclick = () => insertCaptureToInput(item, canContext);
    btns.appendChild(insertBtn);

    const copyBtn = document.createElement('button');
    copyBtn.className = 'shot-btn';
    copyBtn.textContent = '📋 复制';
    copyBtn.onclick = () => copyCapture(item.fileName);
    btns.appendChild(copyBtn);

    const pinBtn = document.createElement('button');
    pinBtn.className = 'shot-btn';
    pinBtn.textContent = '📌 贴图';
    pinBtn.onclick = () => pinCapture(item.fileName);
    btns.appendChild(pinBtn);

    const delBtn = document.createElement('button');
    delBtn.className = 'shot-btn del';
    delBtn.textContent = '🗑';
    delBtn.title = '删除截图';
    delBtn.onclick = () => deleteCapture(item.fileName);
    btns.appendChild(delBtn);

    card.appendChild(thumbWrap);
    card.appendChild(meta);
    card.appendChild(btns);
    grid.appendChild(card);
  }

  wrap.appendChild(grid);
}

async function refreshState() {
  try {
    const res = await app.callServerTool({ name: 'app_get_state', arguments: {} });
    const data = res.structuredContent as unknown as PanelState | undefined;
    if (data) renderState(data);
  } catch (e) {
    showToast('刷新失败: ' + String(e));
  }
}

async function triggerCapture(mode: 'region' | 'fullscreen', delayMs: number, hideWindow?: boolean) {
  if (busy) return;
  setBusy(true);
  const willHide = typeof hideWindow === 'boolean' ? hideWindow : Boolean(currentState?.settings.hideWindow);
  showToast(
    delayMs > 0
      ? `${delayMs / 1000} 秒后开始截图…`
      : willHide
        ? '正在隐藏反重力窗口并启动截图…'
        : '正在启动 QQ 截图遮罩…'
  );
  try {
    const args: Record<string, unknown> = { mode, delayMs };
    if (typeof hideWindow === 'boolean') args.hideWindow = hideWindow;
    const res = await app.callServerTool({
      name: 'capture_screen',
      arguments: args,
    });
    const sc = res.structuredContent as { result?: { status: string; action?: string; width?: number; height?: number }; state?: PanelState } | undefined;
    if (sc?.state) renderState(sc.state);
    if (sc?.result?.status === 'ok') {
      showToast(`已截图 (${sc.result.width}×${sc.result.height}) 并复制到剪贴板`);
    } else {
      showToast('已取消截图');
    }
  } catch (e) {
    showToast('截图调用失败: ' + String(e));
  } finally {
    setBusy(false);
  }
}

async function copyCapture(fileName: string) {
  try {
    await app.callServerTool({ name: 'app_copy_capture', arguments: { fileName } });
    showToast('已复制到剪贴板，可直接 Ctrl+V 粘贴');
  } catch {
    showToast('复制失败');
  }
}

async function pinCapture(fileName: string) {
  try {
    await app.callServerTool({ name: 'app_pin_capture', arguments: { fileName } });
    showToast('已贴图置顶到桌面（双击或 Esc 关闭）');
  } catch {
    showToast('贴图失败');
  }
}

async function deleteCapture(fileName: string) {
  try {
    const res = await app.callServerTool({ name: 'app_delete_capture', arguments: { fileName } });
    const data = res.structuredContent as unknown as PanelState | undefined;
    if (data) renderState(data);
    showToast('已删除');
  } catch {
    showToast('删除失败');
  }
}

async function configureDaemon(
  enabled: boolean,
  hotkey: string,
  extra?: { hideWindow?: boolean; autoPaste?: boolean; showComposerButton?: boolean }
) {
  try {
    const args: Record<string, unknown> = { enabled, hotkey, ...(extra || {}) };
    const res = await app.callServerTool({
      name: 'app_configure_daemon',
      arguments: args,
    });
    const data = res.structuredContent as unknown as PanelState | undefined;
    if (data) renderState(data);
    if (extra && typeof extra.hideWindow === 'boolean') {
      showToast(extra.hideWindow ? '已开启：截图时默认隐藏反重力窗口' : '已关闭：截图时保留反重力窗口');
    } else if (extra && typeof extra.autoPaste === 'boolean') {
      showToast(extra.autoPaste ? '已开启：截完自动粘贴入框（不发送）' : '已关闭：仅复制到剪贴板');
    } else if (extra && typeof extra.showComposerButton === 'boolean') {
      showToast(extra.showComposerButton ? '已开启对话框下侧截图按钮' : '已隐藏对话框下侧截图按钮');
    } else {
      showToast(enabled ? `快捷键已更新为 ${hotkey}` : '已关闭后台快捷键守护');
    }
  } catch (e) {
    showToast('配置失败: ' + String(e));
  }
}

async function insertCaptureToInput(item: CaptureItem, canContext: boolean) {
  try {
    if (canContext) {
      await app.updateModelContext({
        content: [
          {
            type: 'text',
            text: `用户在输入框中附带了屏幕截图，请使用 read_file 读取图片路径查看内容：${item.path} (${item.width}x${item.height})`,
            _meta: {
              'com.google.antigravity/ui': {
                label: `📸 ${item.fileName}`,
              },
            },
          } as unknown as { type: 'text'; text: string },
        ],
      });
    }
    await app.callServerTool({ name: 'app_paste_capture', arguments: { fileName: item.fileName } });
    showToast('已放入对话框（未发送），可直接补充文字后发送');
  } catch (e) {
    showToast('放入输入框失败: ' + String(e));
  }
}

// Wire DOM events
$('btnRegion').onclick = () => triggerCapture('region', 0);
$('btnHideRegion').onclick = () => triggerCapture('region', 0, true);
$('btnDelay').onclick = () => triggerCapture('region', 3000);
$('btnFull').onclick = () => triggerCapture('fullscreen', 0);
$('btnRefresh').onclick = () => refreshState();
$('btnFolder').onclick = () => app.callServerTool({ name: 'app_open_folder', arguments: {} });
$('chkDaemon').onchange = () => {
  const enabled = ($('chkDaemon') as HTMLInputElement).checked;
  const hk = ($('inputHotkey') as HTMLInputElement).value.trim() || currentState?.settings.hotkey || 'Ctrl+Alt+A';
  configureDaemon(enabled, hk);
};
$('chkHideWindow').onchange = () => {
  const hideWindow = ($('chkHideWindow') as HTMLInputElement).checked;
  const enabled = ($('chkDaemon') as HTMLInputElement).checked;
  const hk = ($('inputHotkey') as HTMLInputElement).value.trim() || currentState?.settings.hotkey || 'Ctrl+Alt+A';
  configureDaemon(enabled, hk, { hideWindow });
};
$('chkAutoPaste').onchange = () => {
  const autoPaste = ($('chkAutoPaste') as HTMLInputElement).checked;
  const enabled = ($('chkDaemon') as HTMLInputElement).checked;
  const hk = ($('inputHotkey') as HTMLInputElement).value.trim() || currentState?.settings.hotkey || 'Ctrl+Alt+A';
  configureDaemon(enabled, hk, { autoPaste });
};
$('chkComposerBtn').onchange = () => {
  const showComposerButton = ($('chkComposerBtn') as HTMLInputElement).checked;
  const enabled = ($('chkDaemon') as HTMLInputElement).checked;
  const hk = ($('inputHotkey') as HTMLInputElement).value.trim() || currentState?.settings.hotkey || 'Ctrl+Alt+A';
  configureDaemon(enabled, hk, { showComposerButton });
};
$('btnApplyHotkey').onclick = () => {
  const hk = ($('inputHotkey') as HTMLInputElement).value.trim();
  if (!hk) return;
  configureDaemon(($('chkDaemon') as HTMLInputElement).checked, hk);
};

// Register MCP App handlers BEFORE connect()
app.ontoolresult = (result) => {
  const sc = result.structuredContent as unknown as PanelState | undefined;
  if (sc && Array.isArray(sc.captures)) {
    renderState(sc);
  }
};

app.onhostcontextchanged = (ctx) => {
  if (ctx.theme) applyDocumentTheme(ctx.theme);
  if (ctx.styles?.variables) applyHostStyleVariables(ctx.styles.variables);
};

async function init() {
  await app.connect();
  const ctx = app.getHostContext();
  if (ctx?.theme) applyDocumentTheme(ctx.theme);
  if (ctx?.styles?.variables) applyHostStyleVariables(ctx.styles.variables);
  if (!currentState) {
    await refreshState();
  }
}

init().catch((err) => {
  showToast('初始化异常: ' + String(err));
});
