using OpenQA.Selenium.Support.UI;
using OpenQA.Selenium;
using SeleniumExtras.WaitHelpers;
using OpenQA.Selenium.Interactions;
using MB.Co.UIRegressionTestSuite.Utils;
using DocumentFormat.OpenXml.Bibliography;

namespace MB.Co.UIRegressionTestSuite.TestEnvironment
{
    public static class WebDriverExtensions
    {
        public static void VisitAsync(this IWebDriver driver, string url)
        {
            driver.Navigate().GoToUrl(url);
        }

        public static void Back(this IWebDriver driver)
        {
            driver.Navigate().Back();
        }

        public static void WaitElement(this IWebDriver driver, By locator)
        {
            var wait = new WebDriverWait(driver, TimeSpan.FromSeconds(60));
            wait.Until(ExpectedConditions.ElementIsVisible(locator));
        }

        public static void WaitElementEnable(this IWebDriver driver, By locator)
        {
            var wait = new WebDriverWait(driver, TimeSpan.FromSeconds(60));
            wait.Until(ExpectedConditions.ElementToBeClickable(locator));
        }

        public static void WaitElementExists(this IWebDriver driver, By locator)
        {
            var wait = new WebDriverWait(driver, TimeSpan.FromSeconds(60));
            wait.Until(ExpectedConditions.ElementExists(locator));
        }

        public static void LoginWaitElementExists(this IWebDriver driver, By locator)
        {
            var wait = new WebDriverWait(driver, TimeSpan.FromSeconds(5));
            wait.Until(ExpectedConditions.ElementExists(locator));
        }

        public static void WaitDownloadedFile(this IWebDriver driver, string folder, string file)
        {
            var wait = new WebDriverWait(driver, TimeSpan.FromSeconds(30));
            wait.Until((w) => FileUtils.CheckFileFromDownloadsFolder(folder, file));
        }

        public static void WaitUntil(this IWebDriver driver, Func<bool> until)
        {
            var wait = new WebDriverWait(driver, TimeSpan.FromSeconds(30));
            wait.Until((w) => until());
        }

        public static IWebElement FindElement(this IWebDriver driver, By locator)
        {
            return driver.FindElement(locator);
        }

        public static IList<IWebElement> Elements(this IWebDriver driver, By locator)
        {
            return driver.FindElements(locator);
        }

        public static string GetText(this IWebDriver driver, By locator)
        {
            return driver.FindElement(locator).Text;
        }

        public static void Write(this IWebDriver driver, By locator, string inputText)
        {
            driver.FindElement(locator).SendKeys(inputText);
        }

        public static void Click(this IWebDriver driver, By locator)
        {
            driver.FindElement(locator).Click();
        }

        public static void MoveToElement(this IWebDriver driver, By locator)
        {
            Actions actions = new Actions(driver);
            actions.MoveToElement(driver.FindElement(locator)).Perform();
        }

        public static Actions MoveToElement(this IWebDriver driver, IWebElement element)
        {
            Actions actions = new Actions(driver);
            return actions.MoveToElement(element);
        }

        public static bool IsDisplayed(this IWebDriver driver, By locator)
        {
            try
            {
                return driver.FindElement(locator).Displayed;
            }
            catch
            {
                return false;
            }
        }

        public static bool WaitForElementDisapper(this IWebDriver driver, By locator)
        {
            try
            {
                while (true)
                {
                    try
                    {
                        if (driver.FindElement(locator).Displayed)
                            continue;
                    }
                    catch (NoSuchElementException)
                    {
                        break;
                    }
                }
                return true;
            }
            catch
            {
                return false;
            }
        }

        public static IWebElement ExecuteJSScript(this IWebDriver driver, string script)
        {
            var executor = (IJavaScriptExecutor)driver;
            return (IWebElement)executor.ExecuteScript(script);
        }
        public static long ExecuteJSScriptForLong(this IWebDriver driver, string script)
        {
            var executor = (IJavaScriptExecutor)driver;
            return (long)executor.ExecuteScript(script);
        }

        public static IWebElement ExecuteJSScript(this IWebDriver driver, string script, IWebElement? element)
        {
            var executor = (IJavaScriptExecutor)driver;
            var exeElement = element == null ? (IWebElement)executor.ExecuteScript(script) : (IWebElement)executor.ExecuteScript(script, element);
            return exeElement;
        }

        public static IWebElement ScrollToElement(this IWebDriver driver, IWebElement? element)
        {
            var executor = (IJavaScriptExecutor)driver;
            return (IWebElement)executor.ExecuteScript("arguments[0].scrollIntoView({ behavior: 'instant', block: 'center', inline: 'center' });", element);
        }
        public static SelectElement SelectElement(this IWebDriver driver, By by)
        {
            var dropDownElement = driver.FindElement(by);
            return new SelectElement(dropDownElement);
        }
        public static IWebElement FindElementSafe(this IWebDriver driver, By by)
        {
            try
            {
                return driver.FindElement(by);
            }
            catch (NoSuchElementException)
            {
                return null;
            }
        }
        public static IWebElement WaitForElementByJs(this IWebDriver driver, string jsQuery, TimeSpan timeout)
        {
            WebDriverWait wait = new WebDriverWait(driver, timeout);
            return wait.Until(drv =>
            {
                return (IWebElement)((IJavaScriptExecutor)drv).ExecuteScript(jsQuery);
            });
        }
    }
}