using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using static System.Net.Mime.MediaTypeNames;

namespace SeleniumTest
{
    public class PoiskVisiblPageTest : IDisposable
    {
        IWebDriver driver = new ChromeDriver();
        public void Dispose()
        {
            driver.Quit();
        }
        //        находить нужные данные;
        [Theory]
        [InlineData("//*[@id=\"notesList\"]/li[1]", "заголовок")]

        public void nepoln_destv_zag_elementstartpageTest(string path, string pathrez)
        {
            driver.Url = "https://test.webmx.ru/";

            string registr = "//*[@id=\"loginTab\"]";
            IWebElement registr_click = driver.FindElement(By.XPath(registr));
            registr_click.Click();

            string input_log = "//*[@id=\"authUsername\"]";
            string input_parol = "//*[@id=\"authPassword\"]";

            string log = "loginlogin1123";
            string par = "loginlogin1123";

            string text = "//*[@id=\"notesList\"]/li";

            IWebElement text_log = driver.FindElement(By.XPath(input_log));
            IWebElement text_parol = driver.FindElement(By.XPath(input_parol));


            text_log.SendKeys(log);
            text_parol.SendKeys(par);
            Thread.Sleep(1000);
            string but_vhod = "//*[@id=\"authSubmit\"]";

            IWebElement buttonelement = driver.FindElement(By.XPath(but_vhod));
            buttonelement.Click();
            Thread.Sleep(2000);
            string kudapisat = "//*[@id=\"noteTitle\"]";
            string chtopisat = "заголовок";
            IWebElement kudapisat_ = driver.FindElement(By.XPath(kudapisat));
            kudapisat_.SendKeys(chtopisat);
            string kudapisatin = "//*[@id=\"noteContent\"]";
            string chtopisatin = "текст текст";
            IWebElement kudapisatin_ = driver.FindElement(By.XPath(kudapisatin));
            kudapisatin_.SendKeys(chtopisatin);
            string butt_path = "//*[@id=\"saveBtn\"]";
            IWebElement butt_path_ = driver.FindElement(By.XPath(butt_path));
            butt_path_.Click();
            Thread.Sleep(1000);

           
            string kuda_pis = "//*[@id=\"searchInput\"]";
            IWebElement kuda_pis_ = driver.FindElement(By.XPath(kuda_pis));
            kuda_pis_.SendKeys(pathrez);
            Thread.Sleep(1000);
        
 IWebElement newelim_ = driver.FindElement(By.XPath(path));

            Thread.Sleep(1000);
            Assert.NotEqual(text, newelim_.Text);
            driver.Close();
        }
        //ограничивать набор отображаемых объектов;
        [Theory]
        [InlineData("//*[@id=\"notesList\"]/li[1]", "заголовок")]

        public void nepolns_destv_zag_elementstartpageTest(string path, string pathrez)
        {
            driver.Url = "https://test.webmx.ru/";

            string registr = "//*[@id=\"loginTab\"]";
            IWebElement registr_click = driver.FindElement(By.XPath(registr));
            registr_click.Click();

            string input_log = "//*[@id=\"authUsername\"]";
            string input_parol = "//*[@id=\"authPassword\"]";

            string log = "loginlogin1123";
            string par = "loginlogin1123";

            IWebElement text_log = driver.FindElement(By.XPath(input_log));
            IWebElement text_parol = driver.FindElement(By.XPath(input_parol));


            text_log.SendKeys(log);
            text_parol.SendKeys(par);
            Thread.Sleep(1000);
            string but_vhod = "//*[@id=\"authSubmit\"]";

            IWebElement buttonelement = driver.FindElement(By.XPath(but_vhod));
            buttonelement.Click();
            Thread.Sleep(2000);
            string kudapisat = "//*[@id=\"noteTitle\"]";
            string chtopisat = "заголовок";
            IWebElement kudapisat_ = driver.FindElement(By.XPath(kudapisat));
            kudapisat_.SendKeys(chtopisat);
            string kudapisatin = "//*[@id=\"noteContent\"]";
            string chtopisatin = "текст текст";
            IWebElement kudapisatin_ = driver.FindElement(By.XPath(kudapisatin));
            kudapisatin_.SendKeys(chtopisatin);
            string butt_path = "//*[@id=\"saveBtn\"]";
            IWebElement butt_path_ = driver.FindElement(By.XPath(butt_path));
            butt_path_.Click();
            Thread.Sleep(1000);


            string kuda_pis = "//*[@id=\"searchInput\"]";
            IWebElement kuda_pis_ = driver.FindElement(By.XPath(kuda_pis));
            kuda_pis_.SendKeys(pathrez);

            string vibor = "//*[@id=\"noteScopeFilter\"]";
            IWebElement vibor_ = driver.FindElement(By.XPath(vibor));
            vibor_.Click();
            string moizam = "//*[@id=\"noteScopeFilter\"]/option[2]";
            IWebElement moizam_ = driver.FindElement(By.XPath(moizam));
            moizam_.Click();
            Thread.Sleep(1000);


            IWebElement newelim_ = driver.FindElement(By.XPath(path));
            Thread.Sleep(1000);
            string text = "//*[@id=\"notesList\"]/li";

            Assert.NotEqual(text, newelim_.Text);
            driver.Close();
        }
        //        менять состав видимых данных в зависимости от выбранных условий.
    }
}
