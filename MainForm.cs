using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.IO;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Microsoft.Win32;

namespace LemonTranslate
{
    public partial class MainForm : Form
    {
        // Registry keys
        private const string RegKeyPath = @"SOFTWARE\LemonTranslate";
        private const string ApiUrlKey = "ApiUrl";
        private const string ModelKey = "Model";
        private const string ApiKeyKey = "ApiKey";

        // Translation prompts - now using LanguageManager
        private string TranslateToChinesePrompt 
        { 
            get { return LanguageManager.PromptTranslateToChinese; } 
        }
        private string TranslateToChinesePrompt2 
        { 
            get { return LanguageManager.PromptTranslateToChineseDetailed; } 
        }
        private string TranslateToEnglishPrompt 
        { 
            get { return LanguageManager.PromptTranslateToEnglish; } 
        }

        // Spinner state
        private System.Windows.Forms.Timer spinnerTimer;
        private int spinnerAngle;

        public MainForm()
        {
            // Initialize language manager first (skip in design mode)
            if (!DesignMode)
            {
                LanguageManager.Initialize();
            }
            InitializeComponent();
            if (!DesignMode)
            {
                ApplyLanguage();
            }
            LoadSettings();
        }

        /// <summary>
        /// 应用界面语言
        /// </summary>
        private void ApplyLanguage()
        {
            // Window title
            this.Text = LanguageManager.FormTitle;

            // Top panel labels
            lblApiUrl.Text = LanguageManager.LabelApiUrl;
            lblModel.Text = LanguageManager.LabelModel;
            lblApiKey.Text = LanguageManager.LabelApiKey;

            // Buttons
            btnTest.Text = LanguageManager.ButtonTest;
            btnSave.Text = LanguageManager.ButtonSave;
            btnTranslateToChinese.Text = LanguageManager.ButtonTranslateToChinese;
            btnTranslateToEnglish.Text = LanguageManager.ButtonTranslateToEnglish;

            // Status label
            lblStatus.Text = LanguageManager.StatusReady;
        }

        private void MainForm_Load(object sender, EventArgs e)
        {
            CheckClipboardOnStartup();
        }

        /// <summary>
        /// 启动时检查剪切板，如果包含英文文本则填充到左侧文本框
        /// </summary>
        private void CheckClipboardOnStartup()
        {
            try
            {
                // 检查剪切板是否包含文本
                if (Clipboard.ContainsText())
                {
                    string clipboardText = Clipboard.GetText();
                    
                    // 检查文本中是否包含英文字母
                    if (!string.IsNullOrEmpty(clipboardText) && ContainsEnglish(clipboardText))
                    {
                        txtSource.Text = clipboardText;
                        lblStatus.Text = LanguageManager.StatusLoadedFromClipboard;
                        lblStatus.ForeColor = Color.Blue;
                    }
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("检查剪切板失败: " + ex.Message);
            }
        }

        /// <summary>
        /// 检查文本中是否包含英文字母
        /// </summary>
        private bool ContainsEnglish(string text)
        {
            foreach (char c in text)
            {
                // 检查是否为英文字母（a-z 或 A-Z）
                if ((c >= 'a' && c <= 'z') || (c >= 'A' && c <= 'Z'))
                {
                    return true;
                }
            }
            return false;
        }

        private void LoadSettings()
        {
            try
            {
                RegistryKey key = Registry.CurrentUser.OpenSubKey(RegKeyPath);
                if (key != null)
                {
                    string apiUrl = key.GetValue(ApiUrlKey) as string;
                    string model = key.GetValue(ModelKey) as string;
                    string apiKey = key.GetValue(ApiKeyKey) as string;
                    if (!string.IsNullOrEmpty(apiUrl))
                        txtApiUrl.Text = apiUrl;
                    if (!string.IsNullOrEmpty(model))
                        txtModel.Text = model;
                    if (!string.IsNullOrEmpty(apiKey))
                        txtApiKey.Text = apiKey;
                    key.Close();
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("加载设置失败: " + ex.Message);
            }
        }

        private void SaveSettings()
        {
            try
            {
                RegistryKey key = Registry.CurrentUser.CreateSubKey(RegKeyPath);
                key.SetValue(ApiUrlKey, txtApiUrl.Text);
                key.SetValue(ModelKey, txtModel.Text);
                key.SetValue(ApiKeyKey, txtApiKey.Text);
                key.Close();
                lblStatus.Text = LanguageManager.StatusSettingsSaved;
                lblStatus.ForeColor = Color.Green;
            }
            catch (Exception ex)
            {
                MessageBox.Show(LanguageManager.MessageSaveFailed + ex.Message, LanguageManager.MessageError, MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            SaveSettings();
        }

        private void btnTest_Click(object sender, EventArgs e)
        {
            TestConnectionAsync();
        }

        private async void TestConnectionAsync()
        {
            string apiUrl = txtApiUrl.Text.Trim();
            string model = txtModel.Text.Trim();
            string apiKey = txtApiKey.Text.Trim();

            if (string.IsNullOrEmpty(apiUrl) || string.IsNullOrEmpty(model))
            {
                MessageBox.Show(LanguageManager.MessageFillApiAndModel, LanguageManager.MessageWarning, MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            btnTest.Enabled = false;
            lblStatus.Text = LanguageManager.StatusTesting;
            lblStatus.ForeColor = Color.Blue;

            try
            {
                using (HttpClient client = new HttpClient())
                {
                    client.Timeout = TimeSpan.FromSeconds(10);
                    if (!string.IsNullOrEmpty(apiKey))
                        client.DefaultRequestHeaders.Add("Authorization", "Bearer " + apiKey);

                    string testUrl = apiUrl.TrimEnd('/') + "/models";
                    HttpResponseMessage response = await client.GetAsync(testUrl);

                    if (response.IsSuccessStatusCode)
                    {
                        lblStatus.Text = LanguageManager.StatusConnected;
                        lblStatus.ForeColor = Color.Green;
                    }
                    else
                    {
                        lblStatus.Text = LanguageManager.StatusConnectionFailed + response.StatusCode;
                        lblStatus.ForeColor = Color.Red;
                    }
                }
            }
            catch (Exception ex)
            {
                lblStatus.Text = LanguageManager.StatusConnectionFailed + ex.Message;
                lblStatus.ForeColor = Color.Red;
            }
            finally
            {
                btnTest.Enabled = true;
            }
        }

        private void btnTranslateToChinese_Click(object sender, EventArgs e)
        {
            string sourceText = txtSource.Text.Trim();
            if (!string.IsNullOrEmpty(sourceText) && !sourceText.Contains(" "))
            {
                TranslateStreamAsync(TranslateToChinesePrompt2, true);
            }
            else
            {
                TranslateStreamAsync(TranslateToChinesePrompt, true);
            }
        }

        private void btnTranslateToEnglish_Click(object sender, EventArgs e)
        {
            TranslateStreamAsync(TranslateToEnglishPrompt, false);
        }

        private async void TranslateStreamAsync(string prompt, bool toChinese)
        {
            string sourceText = toChinese ? txtSource.Text.Trim() : txtTarget.Text.Trim();
            if (string.IsNullOrEmpty(sourceText))
            {
                MessageBox.Show(LanguageManager.MessageInputContent, LanguageManager.MessageWarning, MessageBoxButtons.OK, MessageBoxIcon.Warning);
                if (toChinese) txtSource.Focus(); else txtTarget.Focus();
                return;
            }

            string apiUrl = txtApiUrl.Text.Trim();
            string model = txtModel.Text.Trim();
            string apiKey = txtApiKey.Text.Trim();

            if (string.IsNullOrEmpty(apiUrl) || string.IsNullOrEmpty(model))
            {
                MessageBox.Show(LanguageManager.MessageConfigureFirst, LanguageManager.MessageWarning, MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // 清空目标文本框，准备接收流式输出
            if (toChinese)
                txtTarget.Text = "";
            else
                txtSource.Text = "";
            SetLoading(true);

            try
            {
                await CallTranslationApiStreamAsync(apiUrl, model, apiKey, sourceText, prompt, toChinese);
                lblStatus.Text = LanguageManager.StatusTranslationCompleted;
                lblStatus.ForeColor = Color.Green;
            }
            catch (Exception ex)
            {
                MessageBox.Show(LanguageManager.MessageTranslationFailed + ex.Message, LanguageManager.MessageError, MessageBoxButtons.OK, MessageBoxIcon.Error);
                lblStatus.Text = LanguageManager.StatusTranslationFailed;
                lblStatus.ForeColor = Color.Red;
            }
            finally
            {
                SetLoading(false);
            }
        }

        private async Task CallTranslationApiStreamAsync(string apiUrl, string model, string apiKey, string sourceText, string prompt, bool toChinese)
        {
            // Build request body with stream enabled
            StringBuilder sb = new StringBuilder();
            sb.Append("{");
            sb.Append("\"model\":\"" + EscapeJson(model) + "\",");
            sb.Append("\"messages\":[");
            sb.Append("{\"role\":\"system\",\"content\":\"" + EscapeJson(prompt) + "\"},");
            sb.Append("{\"role\":\"user\",\"content\":\"" + EscapeJson(sourceText) + "\"}");
            sb.Append("],");
            sb.Append("\"temperature\":0.3,");
            sb.Append("\"stream\":true");
            sb.Append("}");

            string json = sb.ToString();
            StringContent content = new StringContent(json, Encoding.UTF8, "application/json");

            using (HttpClient client = new HttpClient())
            {
                client.Timeout = TimeSpan.FromSeconds(120);
                if (!string.IsNullOrEmpty(apiKey))
                    client.DefaultRequestHeaders.Add("Authorization", "Bearer " + apiKey);

                string fullUrl = apiUrl.TrimEnd('/') + "/chat/completions";
                HttpRequestMessage request = new HttpRequestMessage(HttpMethod.Post, fullUrl);
                request.Content = content;

                HttpResponseMessage response = await client.SendAsync(request, HttpCompletionOption.ResponseHeadersRead);

                if (!response.IsSuccessStatusCode)
                {
                    string errorContent = await response.Content.ReadAsStringAsync();
                    throw new Exception("API返回错误: " + response.StatusCode + " - " + errorContent);
                }

                // Read the stream
                using (var stream = await response.Content.ReadAsStreamAsync())
                using (var reader = new StreamReader(stream, Encoding.UTF8))
                {
                    StringBuilder fullContent = new StringBuilder();

                    while (!reader.EndOfStream)
                    {
                        string line = await reader.ReadLineAsync();
                        if (string.IsNullOrEmpty(line)) continue;

                        // SSE format: "data: {...}"
                        if (line.StartsWith("data:"))
                        {
                            string data = line.Substring(5).Trim();
                            if (data == "[DONE]")
                            {
                                break;
                            }

                            // Parse the JSON and extract content
                            string contentText = ExtractContentFromStreamChunk(data);
                            if (!string.IsNullOrEmpty(contentText))
                            {
                                fullContent.Append(contentText);

                                // 使用 BeginInvoke 确保在UI线程上更新，避免阻塞
                                string currentContent = fullContent.ToString();
                                if (toChinese)
                                {
                                    txtTarget.BeginInvoke(new Action(() =>
                                    {
                                        txtTarget.Text = currentContent;
                                    }));
                                }
                                else
                                {
                                    txtSource.BeginInvoke(new Action(() =>
                                    {
                                        txtSource.Text = currentContent;
                                    }));
                                }
                            }
                        }

                        // 让UI线程有机会处理更新
                        await Task.Delay(10);
                    }
                }
            }
        }

        private string ExtractContentFromStreamChunk(string chunk)
        {
            try
            {
                // Find "content":"..." pattern
                int contentIndex = chunk.IndexOf("\"content\":\"");
                if (contentIndex < 0) return "";

                contentIndex += "\"content\":\"".Length;
                if (contentIndex >= chunk.Length) return "";

                StringBuilder result = new StringBuilder();
                int i = contentIndex;
                while (i < chunk.Length)
                {
                    char c = chunk[i];
                    if (c == '\\')
                    {
                        if (i + 1 < chunk.Length)
                        {
                            char next = chunk[i + 1];
                            switch (next)
                            {
                                case '"': result.Append('"'); i += 2; continue;
                                case '\\': result.Append('\\'); i += 2; continue;
                                case 'n': result.Append('\n'); i += 2; continue;
                                case 'r': result.Append('\r'); i += 2; continue;
                                case 't': result.Append('\t'); i += 2; continue;
                            }
                        }
                        result.Append(c);
                        i++;
                    }
                    else if (c == '"')
                    {
                        break;
                    }
                    else
                    {
                        result.Append(c);
                        i++;
                    }
                }
                return result.ToString();
            }
            catch
            {
                return "";
            }
        }

        private string EscapeJson(string s)
        {
            StringBuilder sb = new StringBuilder();
            foreach (char c in s)
            {
                switch (c)
                {
                    case '"': sb.Append("\\\""); break;
                    case '\\': sb.Append("\\\\"); break;
                    case '\b': sb.Append("\\b"); break;
                    case '\f': sb.Append("\\f"); break;
                    case '\n': sb.Append("\\n"); break;
                    case '\r': sb.Append("\\r"); break;
                    case '\t': sb.Append("\\t"); break;
                    default:
                        if (c < ' ')
                            sb.AppendFormat("\\u{0:X4}", (int)c);
                        else
                            sb.Append(c);
                        break;
                }
            }
            return sb.ToString();
        }

        private void SetLoading(bool isLoading)
        {
            if (isLoading)
            {
                loadingSpinner.Visible = true;
                btnTranslateToChinese.Enabled = false;
                btnTranslateToEnglish.Enabled = false;
                txtSource.Enabled = false;
                txtTarget.Enabled = false;
                txtApiUrl.Enabled = false;
                txtModel.Enabled = false;
                txtApiKey.Enabled = false;
                btnTest.Enabled = false;
                btnSave.Enabled = false;

                spinnerAngle = 0;
                spinnerTimer = new System.Windows.Forms.Timer();
                spinnerTimer.Interval = 100;
                spinnerTimer.Tick += spinnerTimer_Tick;
                spinnerTimer.Start();
            }
            else
            {
                loadingSpinner.Visible = false;
                btnTranslateToChinese.Enabled = true;
                btnTranslateToEnglish.Enabled = true;
                txtSource.Enabled = true;
                txtTarget.Enabled = true;
                txtApiUrl.Enabled = true;
                txtModel.Enabled = true;
                txtApiKey.Enabled = true;
                btnTest.Enabled = true;
                btnSave.Enabled = true;

                if (spinnerTimer != null)
                {
                    spinnerTimer.Stop();
                    spinnerTimer.Dispose();
                    spinnerTimer = null;
                }
            }
        }

        private void spinnerTimer_Tick(object sender, EventArgs e)
        {
            spinnerAngle = (spinnerAngle + 30) % 360;
            try
            {
                Bitmap bmp = new Bitmap(24, 24);
                using (Graphics g = Graphics.FromImage(bmp))
                {
                    g.Clear(Color.Transparent);
                    g.SmoothingMode = SmoothingMode.AntiAlias;
                    using (Pen pen = new Pen(Color.FromArgb(0, 120, 215), 3))
                    {
                        g.TranslateTransform(12, 12);
                        g.RotateTransform(spinnerAngle);
                        g.TranslateTransform(-12, -12);
                        g.DrawArc(pen, 2, 2, 20, 20, 0, 270);
                    }
                }
                loadingSpinner.Image = bmp;
            }
            catch { }
        }

        private void txtSource_TextChanged(object sender, EventArgs e)
        {
            btnTranslateToChinese.Enabled = !string.IsNullOrEmpty(txtSource.Text.Trim());
        }

        private void txtTarget_TextChanged(object sender, EventArgs e)
        {
            btnTranslateToEnglish.Enabled = !string.IsNullOrEmpty(txtTarget.Text.Trim());
        }
    }
}
