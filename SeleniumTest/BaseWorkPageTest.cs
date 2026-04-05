using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SeleniumTest
{
    public class BaseWorkPageTest : IDisposable
    {
        IWebDriver driver = new ChromeDriver();
        public void Dispose()
        {
            driver.Quit();
        }
        //        отображение основной части интерфейса после выполнения входа;
        [Fact]
        public void otobraxh_poslevhoda_elementstartpageTest()      //        сценарии завершения работы пользователя;//изменение состояния приложения после успешной авторизации.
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
            string vihod_btn_path = "//*[@id=\"logoutBtn\"]";
            IWebElement vihod_btn = driver.FindElement(By.XPath(vihod_btn_path));
            
            Assert.True(vihod_btn.Displayed);//если есть, значит новый пользователь создался и он вышел перешел
            driver.Close();
        }
        //доступность базовых элементов управления;
        [Theory]
        [InlineData("//*[@id=\"newNoteBtn\"]")]
        [InlineData("//*[@id=\"noteScopeFilter\"]")]
        [InlineData("//*[@id=\"saveBtn\"]")]
        [InlineData("//*[@id=\"notesList\"]/li")]
        public void otobraxh_norm_poslevhoda_elementstartpageTest(string xpath)      //        сценарии завершения работы пользователя;//изменение состояния приложения после успешной авторизации.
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
            Thread.Sleep(1000);
            string vihod_btn_path = "//*[@id=\"logoutBtn\"]";
   
            IWebElement element = driver.FindElement(By.XPath(xpath));

            Assert.True(element.Displayed);//если есть, значит новый пользователь создался и он вышел перешел
            driver.Close();
        }
        //        корректность переходов между рабочими состояниями;
        [Fact]
        public void izm_poslevhoda_elementstartpageTest()   //изменение содержимого страницы в зависимости от действий пользователя.   {
        { driver.Url = "https://test.webmx.ru/";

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
            string vihod_btn_path = "//*[@id=\"logoutBtn\"]";
            IWebElement vihod_btn = driver.FindElement(By.XPath(vihod_btn_path));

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
            string newelim = "//*[@id=\"notesList\"]/li";
            IWebElement newelim_ = driver.FindElement(By.XPath(newelim));

            Assert.True(newelim_.Displayed);
            driver.Close();
        }


    }
}
