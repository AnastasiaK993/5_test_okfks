using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
namespace SeleniumTest
{
    public class StartPageTest : IDisposable
    {
        IWebDriver driver = new ChromeDriver();
        public void Dispose()
        {
            driver.Quit();
        }

        //        доступность основных элементов начального экрана;      //        стартовое состояние приложения;
        [Fact]
        public void reg_butt_elementstartpageTest()
        {
            driver.Url = "https://test.webmx.ru/";
            

            string registr = "//*[@id=\"registerTab\"]";

            IWebElement registr_click = driver.FindElement(By.XPath(registr));
            registr_click.Click();
            Thread.Sleep(1000);

            string but_registr = "//*[@id=\"authSubmit\"]";
            IWebElement buttonelement = driver.FindElement(By.XPath(but_registr));


            Assert.True(buttonelement.Displayed);//кнопка есть
            driver.Close();
        }
        [Fact]
        public void text_log_elementstartpageTest()
        {
            driver.Url = "https://test.webmx.ru/";

            string registr = "//*[@id=\"registerTab\"]";

            IWebElement registr_click = driver.FindElement(By.XPath(registr));
            registr_click.Click();
            Thread.Sleep(1000);
            string input_log = "//*[@id=\"authUsername\"]";
           
            IWebElement text_log = driver.FindElement(By.XPath(input_log));
            
            Assert.True(text_log.Displayed);//блок текста есть
            driver.Close();
        }
        [Fact]
        public void parol_elementstartpageTest()
        {
            driver.Url = "https://test.webmx.ru/";

            string registr = "//*[@id=\"registerTab\"]";

            IWebElement registr_click = driver.FindElement(By.XPath(registr));
            registr_click.Click();
            Thread.Sleep(1000);
            string input_log = "//*[@id=\"authPassword\"]";

            IWebElement text_log = driver.FindElement(By.XPath(input_log));

            Assert.True(text_log.Displayed);//блок текста есть
            driver.Close();
        }

  
        [Fact]
        public void perehod_reg_elementstartpageTest()//        переходы между режимами, доступными неавторизованному пользователю;

        {
            driver.Url = "https://test.webmx.ru/";

            string registr = "//*[@id=\"registerTab\"]";

            IWebElement registr_click = driver.FindElement(By.XPath(registr));
            registr_click.Click();

            Thread.Sleep(1000);
            string vhod_but = "//*[@id=\"loginTab\"]";
            IWebElement buttonelement_vhod = driver.FindElement(By.XPath(vhod_but));
            buttonelement_vhod.Click();
            Thread.Sleep(1000);
            string but_vhod = "//*[@id=\"authSubmit\"]";
            IWebElement buttonelement = driver.FindElement(By.XPath(but_vhod));

            Assert.True(buttonelement.Displayed);//блок если есть ,значит переход был совершен, перехо на экран вход
            driver.Close();
        }

        [Fact]
        public void perehod_vhod_elementstartpageTest()

        {
            driver.Url = "https://test.webmx.ru/";

            string registr = "//*[@id=\"loginTab\"]";

            IWebElement registr_click = driver.FindElement(By.XPath(registr));
            registr_click.Click();

            Thread.Sleep(1000);
            string vhod_but = "//*[@id=\"registerTab\"]";
            IWebElement buttonelement_vhod = driver.FindElement(By.XPath(vhod_but));
            buttonelement_vhod.Click();
            Thread.Sleep(1000);
            string but_vhod = "//*[@id=\"authSubmit\"]";
            IWebElement buttonelement = driver.FindElement(By.XPath(but_vhod));

            Assert.True(buttonelement.Displayed);//блок если есть ,значит переход был совершен, переходу на экран рег
            driver.Close();
        }

       
    }
}