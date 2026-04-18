using System;
using System.Globalization;
using System.Threading;

namespace LemonTranslate
{
    /// <summary>
    /// 多语言资源管理器，根据系统语言自动切换界面语言
    /// </summary>
    public static class LanguageManager
    {
        private static bool _isChinese;

        /// <summary>
        /// 是否为中文界面
        /// </summary>
        public static bool IsChinese 
        { 
            get { return _isChinese; } 
        }

        /// <summary>
        /// 初始化语言设置，根据操作系统语言自动选择
        /// </summary>
        public static void Initialize()
        {
            // 获取当前系统的UI语言
            CultureInfo currentCulture = Thread.CurrentThread.CurrentUICulture;
            
            // 检查是否为简体中文或繁体中文
            _isChinese = currentCulture.Name.StartsWith("zh", StringComparison.OrdinalIgnoreCase);
            
            string languageType = IsChinese ? "中文" : "英文";
            System.Diagnostics.Debug.WriteLine("系统语言: " + currentCulture.Name + ", 使用" + languageType + "界面");
        }

        #region 窗口标题
        public static string FormTitle 
        { 
            get { return IsChinese ? "柠檬翻译助手" : "Lemon Translate"; } 
        }
        #endregion

        #region 顶部面板标签
        public static string LabelApiUrl 
        { 
            get { return IsChinese ? "API地址:" : "API URL:"; } 
        }
        public static string LabelModel 
        { 
            get { return IsChinese ? "模型:" : "Model:"; } 
        }
        public static string LabelApiKey 
        { 
            get { return IsChinese ? "API Key:" : "API Key:"; } 
        }
        #endregion

        #region 按钮文本
        public static string ButtonTest 
        { 
            get { return IsChinese ? "测试连接" : "Test Connection"; } 
        }
        public static string ButtonSave 
        { 
            get { return IsChinese ? "保存设置" : "Save Settings"; } 
        }
        public static string ButtonTranslateToChinese 
        { 
            get { return IsChinese ? "译中 →" : "To CN →"; } 
        }
        public static string ButtonTranslateToEnglish 
        { 
            get { return IsChinese ? "← 译英" : "← To EN"; } 
        }
        #endregion

        #region 状态消息
        public static string StatusReady 
        { 
            get { return IsChinese ? "就绪" : "Ready"; } 
        }
        public static string StatusTesting 
        { 
            get { return IsChinese ? "测试连接中..." : "Testing connection..."; } 
        }
        public static string StatusConnected 
        { 
            get { return IsChinese ? "连接成功!" : "Connection successful!"; } 
        }
        public static string StatusConnectionFailed 
        { 
            get { return IsChinese ? "连接失败: " : "Connection failed: "; } 
        }
        public static string StatusTranslating 
        { 
            get { return IsChinese ? "翻译中..." : "Translating..."; } 
        }
        public static string StatusTranslationCompleted 
        { 
            get { return IsChinese ? "翻译完成" : "Translation completed"; } 
        }
        public static string StatusTranslationFailed 
        { 
            get { return IsChinese ? "翻译失败" : "Translation failed"; } 
        }
        public static string StatusSettingsSaved 
        { 
            get { return IsChinese ? "设置已保存到注册表" : "Settings saved to registry"; } 
        }
        public static string StatusLoadedFromClipboard 
        { 
            get { return IsChinese ? "已从剪切板加载英文内容" : "English content loaded from clipboard"; } 
        }
        #endregion

        #region 提示消息
        public static string MessageFillApiAndModel 
        { 
            get { return IsChinese ? "请填写API地址和模型名称" : "Please fill in API URL and Model name"; } 
        }
        public static string MessageInputContent 
        { 
            get { return IsChinese ? "请输入要翻译的内容" : "Please enter content to translate"; } 
        }
        public static string MessageConfigureFirst 
        { 
            get { return IsChinese ? "请先配置API地址和模型" : "Please configure API URL and Model first"; } 
        }
        public static string MessageError 
        { 
            get { return IsChinese ? "错误" : "Error"; } 
        }
        public static string MessageWarning 
        { 
            get { return IsChinese ? "提示" : "Warning"; } 
        }
        public static string MessageSaveFailed 
        { 
            get { return IsChinese ? "保存设置失败: " : "Failed to save settings: "; } 
        }
        public static string MessageTranslationFailed 
        { 
            get { return IsChinese ? "翻译失败: " : "Translation failed: "; } 
        }
        #endregion

        #region 翻译提示词
        public static string PromptTranslateToChinese 
        { 
            get { return IsChinese ? "请将输入的英文翻译成中文。" : "Please translate the input English text to Chinese."; } 
        }
        public static string PromptTranslateToChineseDetailed 
        { 
            get { return IsChinese ? "请输出英文单词的详细中文解释，音标，用法，例句等" : "Please provide detailed Chinese explanation, phonetic notation, usage, example sentences for the English word"; } 
        }
        public static string PromptTranslateToEnglish 
        { 
            get { return IsChinese ? "请将输入的中文翻译成英文。" : "Please translate the input Chinese text to English."; } 
        }
        #endregion
    }
}
