using System;
using System.Drawing;
using System.IO;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Threading;

namespace AirLink
{
    internal class TextBridgeServer : IDisposable
    {
        private TcpListener _listener;
        private Thread _acceptThread;
        private volatile bool _running;
        private readonly string _text;
        private readonly string _deviceLabel;
        public readonly string Token;
        public readonly int Port;
        private int _pageHits;
        private volatile bool _copyConfirmed;
        private string _lastError = "";

        public TextBridgeServer(string text, string deviceLabel)
        {
            _text = text ?? "";
            _deviceLabel = deviceLabel ?? "";
            Token = Guid.NewGuid().ToString("N").Substring(0, 18);
            _listener = new TcpListener(IPAddress.Loopback, 0);
            _listener.Start();
            Port = ((IPEndPoint)_listener.LocalEndpoint).Port;
            _running = true;
            _acceptThread = new Thread(AcceptLoop);
            _acceptThread.IsBackground = true;
            _acceptThread.Start();
        }

        public int PageHits
        {
            get { return _pageHits; }
        }

        public bool CopyConfirmed
        {
            get { return _copyConfirmed; }
        }

        public string LastError
        {
            get { return _lastError; }
        }

        private void AcceptLoop()
        {
            while (_running)
            {
                TcpClient client = null;
                try
                {
                    client = _listener.AcceptTcpClient();
                    ThreadPool.QueueUserWorkItem(delegate(object state) { HandleClient((TcpClient)state); }, client);
                }
                catch (Exception ex)
                {
                    if (_running) _lastError = ex.Message;
                    if (client != null) { try { client.Close(); } catch { } }
                    if (_running) Thread.Sleep(100);
                }
            }
        }

        private void HandleClient(TcpClient client)
        {
            try
            {
                client.ReceiveTimeout = 8000;
                using (client)
                using (NetworkStream ns = client.GetStream())
                {
                    string request = ReadHeaders(ns);
                    if (string.IsNullOrEmpty(request)) return;
                    string first = request.Split(new char[] { '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries)[0];
                    string[] bits = first.Split(' ');
                    string path = bits.Length > 1 ? bits[1] : "/";
                    int q = path.IndexOf('?');
                    if (q >= 0) path = path.Substring(0, q);

                    if (path == "/favicon.ico")
                    {
                        WriteResponse(ns, "204 No Content", "image/x-icon", new byte[0]);
                        return;
                    }
                    if (path == "/t/" + Token + "/done")
                    {
                        _copyConfirmed = true;
                        WriteResponse(ns, "204 No Content", "text/plain; charset=utf-8", new byte[0]);
                        return;
                    }
                    if (path == "/" || path == "/t/" + Token)
                    {
                        Interlocked.Increment(ref _pageHits);
                        byte[] body = Encoding.UTF8.GetBytes(BuildPage());
                        WriteResponse(ns, "200 OK", "text/html; charset=utf-8", body);
                        return;
                    }
                    byte[] notFound = Encoding.UTF8.GetBytes("Not found");
                    WriteResponse(ns, "404 Not Found", "text/plain; charset=utf-8", notFound);
                }
            }
            catch (Exception ex)
            {
                _lastError = ex.Message;
            }
            finally
            {
                try { client.Close(); } catch { }
            }
        }

        private static string ReadHeaders(NetworkStream ns)
        {
            byte[] buffer = new byte[4096];
            MemoryStream ms = new MemoryStream();
            int total = 0;
            while (total < 16384)
            {
                int n;
                try { n = ns.Read(buffer, 0, buffer.Length); }
                catch { break; }
                if (n <= 0) break;
                ms.Write(buffer, 0, n);
                total += n;
                string s = Encoding.ASCII.GetString(ms.ToArray());
                if (s.IndexOf("\r\n\r\n") >= 0) return s;
            }
            return Encoding.ASCII.GetString(ms.ToArray());
        }

        private static void WriteResponse(NetworkStream ns, string status, string contentType, byte[] body)
        {
            string header = "HTTP/1.1 " + status + "\r\n" +
                            "Content-Type: " + contentType + "\r\n" +
                            "Content-Length: " + body.Length + "\r\n" +
                            "Cache-Control: no-store, no-cache, must-revalidate\r\n" +
                            "Pragma: no-cache\r\n" +
                            "Connection: close\r\n\r\n";
            byte[] hb = Encoding.ASCII.GetBytes(header);
            ns.Write(hb, 0, hb.Length);
            if (body.Length > 0) ns.Write(body, 0, body.Length);
            ns.Flush();
        }

        private string BuildPage()
        {
            string preview = _text;
            string note = "";
            if (preview.Length > 60000)
            {
                preview = preview.Substring(0, 60000);
                note = L.T("<div class=\"more\">预览已截断，复制按钮仍会复制完整文本（") + _text.Length + L.T(" 字符）</div>");
            }
            string encodedPreview = HtmlEncode(preview);
            string encodedPayload = HtmlEncode(_text);
            string safeDevice = HtmlEncode(_deviceLabel);
            int chars = _text.Length;
            int lines = 1;
            for (int i = 0; i < _text.Length; i++) if (_text[i] == '\n') lines++;
            string lineText = lines.ToString() + L.T(" 行 · ") + chars.ToString() + L.T(" 字符");

            StringBuilder sb = new StringBuilder();
            sb.Append("<!doctype html><html lang=\"zh-CN\"><head><meta charset=\"utf-8\">");
            sb.Append("<meta name=\"viewport\" content=\"width=device-width,initial-scale=1,viewport-fit=cover\">");
            sb.Append(L.T("<title>AirLink 文本桥</title><style>"));
            sb.Append("*{box-sizing:border-box;-webkit-tap-highlight-color:transparent}");
            sb.Append("html,body{margin:0;min-height:100%;background:#0a0e16;color:#e9effa;font-family:-apple-system,BlinkMacSystemFont,'Noto Sans SC','Microsoft YaHei',sans-serif}");
            sb.Append("body{display:flex;align-items:center;justify-content:center;padding:28px;background:radial-gradient(900px 500px at 15% -10%,rgba(91,140,255,.18),transparent 60%),radial-gradient(700px 500px at 110% 100%,rgba(123,108,255,.12),transparent 60%),#0a0e16}");
            sb.Append(".card{width:min(760px,100%);background:#141a26;border:1px solid #263149;border-radius:26px;padding:30px;box-shadow:0 28px 90px rgba(0,0,0,.5)}");
            sb.Append(".eyebrow{display:flex;align-items:center;gap:9px;color:#7f93b3;font-size:13px;letter-spacing:.12em;text-transform:uppercase}");
            sb.Append(".dot{width:8px;height:8px;border-radius:50%;background:#32d583;box-shadow:0 0 12px rgba(50,213,131,.8)}");
            sb.Append("h1{font-size:30px;line-height:1.25;margin:14px 0 6px;letter-spacing:-.02em}");
            sb.Append(".sub{margin:0 0 18px;color:#96a5bc;font-size:15px;line-height:1.6}");
            sb.Append(".preview{white-space:pre-wrap;overflow-wrap:anywhere;max-height:46vh;overflow:auto;background:#0c121e;border:1px solid #222c3f;border-radius:16px;padding:18px;font:15px/1.7 'SFMono-Regular',Consolas,'Noto Sans Mono',monospace;color:#dbe6f6;margin:0 0 18px}");
            sb.Append(".more{color:#ffb547;font-size:13px;margin:-8px 0 16px}");
            sb.Append("#copyBtn{display:block;width:100%;padding:19px 20px;border:0;border-radius:15px;background:linear-gradient(135deg,#5b8cff,#7b6cff);color:#fff;font:700 19px/1.2 -apple-system,BlinkMacSystemFont,'Noto Sans SC','Microsoft YaHei',sans-serif;box-shadow:0 12px 30px rgba(91,140,255,.3);cursor:pointer}");
            sb.Append("#copyBtn:active{transform:scale(.99)}");
            sb.Append("#copyBtn.done{background:linear-gradient(135deg,#1f9d69,#32d583);box-shadow:0 12px 30px rgba(50,213,131,.24)}");
            sb.Append("#status{min-height:24px;margin:14px 0 0;text-align:center;color:#96a5bc;font-size:14px}");
            sb.Append(".meta{display:flex;justify-content:space-between;gap:14px;margin-top:18px;padding-top:16px;border-top:1px solid #222c3f;color:#5f6f86;font-size:12px}");
            sb.Append("#payload{position:fixed;left:-9999px;top:0;width:1px;height:1px;opacity:0}");
            sb.Append("@media(max-width:520px){body{padding:14px}.card{padding:22px;border-radius:20px}h1{font-size:24px}.preview{max-height:42vh;font-size:14px}}");
            sb.Append("</style></head><body><main class=\"card\">");
            sb.Append(L.T("<div class=\"eyebrow\"><span class=\"dot\"></span>AIRLINK · 电脑 → 设备</div>"));
            sb.Append(L.T("<h1>文本已送达</h1>"));
            sb.Append(L.T("<p class=\"sub\">点一下下面的按钮，文本就会写入这台设备的剪贴板，然后可以直接粘贴到任何输入框。</p>"));
            sb.Append("<pre class=\"preview\">").Append(encodedPreview).Append("</pre>");
            sb.Append(note);
            sb.Append(L.T("<button id=\"copyBtn\" type=\"button\" onclick=\"copyText()\">复制到剪贴板</button>"));
            sb.Append(L.T("<p id=\"status\">等待确认</p>"));
            sb.Append("<div class=\"meta\"><span>").Append(lineText).Append("</span><span>");
            if (safeDevice.Length > 0) sb.Append(safeDevice); else sb.Append(L.T("Android 设备"));
            sb.Append("</span></div>");
            sb.Append("<textarea id=\"payload\" readonly>").Append(encodedPayload).Append("</textarea>");
            sb.Append("<script>");
            sb.Append("var payload=document.getElementById('payload'),btn=document.getElementById('copyBtn'),status=document.getElementById('status');");
            sb.Append("function confirmDone(){try{if(window.fetch){fetch(location.pathname.replace(/\\/$/,'')+'/done',{method:'POST',cache:'no-store'}).catch(function(){});}}catch(e){}}");
            sb.Append(L.T("function done(ok,msg){if(ok){btn.className='done';btn.textContent='已复制到剪贴板';status.textContent='✓ 已复制到剪贴板，可以去粘贴了';confirmDone();}else{status.textContent=msg||'复制失败，请长按上方文本手动复制';}}"));
            sb.Append(L.T("function fallback(){try{payload.focus();payload.select();var ok=document.execCommand('copy');done(ok,ok?'':'请长按上方文本手动复制');}catch(e){done(false,'请长按上方文本手动复制');}}"));
            sb.Append("function copyText(){if(navigator.clipboard&&navigator.clipboard.writeText){navigator.clipboard.writeText(payload.value).then(function(){done(true);},function(){fallback();});}else{fallback();}}");
            sb.Append("window.addEventListener('load',function(){try{btn.focus();}catch(e){}});");
            sb.Append("</script></main></body></html>");
            return sb.ToString();
        }

        private static string HtmlEncode(string text)
        {
            if (text == null) return "";
            return text.Replace("&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("\"", "&quot;");
        }

        public void Stop()
        {
            _running = false;
            try { if (_listener != null) _listener.Stop(); } catch { }
            try { if (_acceptThread != null) _acceptThread.Join(800); } catch { }
        }

        public void Dispose()
        {
            Stop();
        }
    }
}