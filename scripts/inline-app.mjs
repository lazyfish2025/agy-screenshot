import fs from 'node:fs';
import path from 'node:path';
import { fileURLToPath } from 'node:url';

const __dirname = path.dirname(fileURLToPath(import.meta.url));
const root = path.resolve(__dirname, '..');
const template = fs.readFileSync(path.join(root, 'src', 'app', 'template.html'), 'utf8');
const bundle = fs.readFileSync(path.join(root, 'dist', 'app', 'bundle.js'), 'utf8');
const safeBundle = bundle.replace(/<\/script>/gi, '<\\/script>');
const output = template.replace('<!-- INLINE_SCRIPT -->', `<script>${safeBundle}</script>`);
fs.mkdirSync(path.join(root, 'dist', 'app'), { recursive: true });
fs.writeFileSync(path.join(root, 'dist', 'app', 'index.html'), output, 'utf8');
console.log(`Built single-file MCP App: ${Buffer.byteLength(output, 'utf8')} bytes`);
