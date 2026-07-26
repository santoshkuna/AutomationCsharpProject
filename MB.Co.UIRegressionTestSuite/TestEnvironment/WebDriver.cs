using DocumentFormat.OpenXml.Bibliography;
using MB.Co.UIRegressionTestSuite.Pages;
using MB.Co.UIRegressionTestSuite.TestEnvironment;
using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using OpenQA.Selenium.Support.UI;
namespace MB.Co.UIRegressionTestSuite.Fixtures
{
    public class WebDriverFixture : IDisposable
    {
        private static IWebDriver webDriver;

        static WebDriverFixture()
        {
            webDriver = Instance;
        }

        public static IWebDriver Instance
        {

            get
            {
                if (webDriver == null)
                {
                    ChromeOptions options = new ChromeOptions();
                    //options.AddArgument("--headless");
                    //options.AddArgument("--disable-gpu");
                    options.AddUserProfilePreference("credentials_enable_service", false);
                    options.AddUserProfilePreference("profile.password_manager_enabled", false);
                    options.AddUserProfilePreference("download.default_directory", TestExecutionFixture.DownloadFiles);
                    options.AddUserProfilePreference("profile.default_content_setting_values.clipboard", 1); // 1: Allow, 2: Block
                    options.AddUserProfilePreference("profile.content_settings.exceptions.clipboard", new Dictionary<string, object>
                    {
                        ["[*.],*"] = new Dictionary<string, int> { ["setting"] = 1 }
                    });
                    options.AddUserProfilePreference("profile.default_content_setting_values.notifications", 1);
                    options.AddArgument("--start-maximized");
                    options.AddExcludedArgument("enable-automation");
                    //options.AddArgument("--incognito");
                    options.AddArgument("--disable-background-timer-throttling");
                    options.AddArgument("--disable-backgrounding-occluded-windows");
                    options.AddArgument("--disable-renderer-backgrounding");
                    //webDriver = new ChromeDriver("C:\\Users\\SANBISW\\Documents\\Automationfixes10thJuly\\co-integration-test\\MB.Co.UIRegressionTestSuite\\bin\\Debug\\net8.0", options);
                    webDriver = new ChromeDriver(options);
                    Login();
                }
                else
                {
                    string originalWindow = webDriver.CurrentWindowHandle;
                    ((IJavaScriptExecutor)webDriver).ExecuteScript("window.open();");
                    IList<string> windowHandles = webDriver.WindowHandles;
                    webDriver.SwitchTo().Window(windowHandles[windowHandles.Count - 1]);
                    webDriver.Navigate().GoToUrl(AppSettings.Get(TestExecutionFixture.Configuration, "BaseUrl"));
                    webDriver.SwitchTo().Window(originalWindow);
                    webDriver.Close();
                    webDriver.SwitchTo().Window(windowHandles[windowHandles.Count - 1]);
                    webDriver.WaitForElementDisapper(By.XPath("//wb-spinner"));
                    WaitForLoadingPage();
                }
                return webDriver;
            }
        }

        private static void WaitForLoadingPage()
        {
            if (TestExecutionFixture.ProductStream.ToLower() != "os")
                webDriver.WaitElement(By.XPath("//wb-heading[text()='Welcome to iBTM']"));
            else
                webDriver.WaitElement(By.XPath("//wb-heading[@name='Order Scheduler Dashboard']"));
        }

        public static void Login()
        {
            webDriver.Navigate().GoToUrl(AppSettings.Get(TestExecutionFixture.Configuration, "BaseUrl"));
            /*webDriver.WaitElement(By.Id("i0116"));
            IWebElement txtEmail = webDriver.FindElementSafe(By.Id("i0116"));
            if (txtEmail == null)
            {
                webDriver.FindElementSafe(By.Id("otherTileText")).Click();
                webDriver.FindElementSafe(By.Id("i0116"));
                txtEmail = webDriver.FindElementSafe(By.Id("i0116"));
            }
            txtEmail.SendKeys(AppSettings.Get(TestExecutionFixture.Configuration, "UserName"));

            IWebElement btnNext = webDriver.FindElement(By.Id("idSIButton9"));
            btnNext.Click();

            var wait = new WebDriverWait(webDriver, new TimeSpan(0, 0, 30));
            IWebElement txtPwd = wait.Until(SeleniumExtras.WaitHelpers.ExpectedConditions.ElementIsVisible(By.Id("password")));
            txtPwd.SendKeys(AppSettings.Get(TestExecutionFixture.Configuration, "Password"));

            IWebElement btnSubmit = webDriver.FindElement(By.Id("loginSubmitButton"));
            btnSubmit.Click();*/
            webDriver.WaitForElementDisapper(By.XPath("//wb-spinner"));
            WaitForLoadingPage();
        }

        private static bool IsUserLoggedIn()
        {
            try
            {
                webDriver.Navigate().GoToUrl(AppSettings.Get(TestExecutionFixture.Configuration, "BaseUrl"));
                webDriver.WaitForElementDisapper(By.XPath("//wb-spinner"));
                webDriver.LoginWaitElementExists(By.XPath("//wb-heading[text()='Welcome to iBTM']"));
                return webDriver.FindElement(By.XPath("//wb-heading[text()='Welcome to iBTM']")).Displayed;
            }
            catch (WebDriverTimeoutException)
            {
                return false;
            }
        }

        public void Dispose()
        {
            if (webDriver != null)
            {
                webDriver.Quit();
                webDriver = null;
            }
        }

        //public static void Close()
        //{
        //    if (instance != null)
        //    {
        //        instance.Quit();
        //        instance = null;
        //    }
        //}

    }

}