using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SeleniumTest
{
    public class blockoperationPageTest : IDisposable
    {
        //        При выборе стратегии тестирования рекомендуется учитывать:
        //позитивные сценарии;
        IWebDriver driver = new ChromeDriver();
        public void Dispose()
        {
            driver.Quit();
        }

        [Theory]
        [InlineData("//*[@id=\"notesList\"]/li", "//*[@id=\"shareBtn\"]")]
        public void otobraxh_poslevhoda_elementstartpageTest(string path, string pathrez)      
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

            IWebElement newelim_ = driver.FindElement(By.XPath(path));
            newelim_.Click();
            Thread.Sleep(1000);

            IWebElement pathrez_ = driver.FindElement(By.XPath(pathrez));

            Assert.True(pathrez_.Displayed);
            driver.Close();//проверяю нажатие по записи
        }
        //        негативные сценарии;
        [Theory]
        [InlineData("//*[@id=\"notesList\"]/li", "//*[@id=\"shareBtn\"]")]
    
        public void zhat_poslevhoda_elementstartpageTest(string path, string pathrez)   //        повторные действия;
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

            IWebElement newelim_ = driver.FindElement(By.XPath(path));
            newelim_.Click();
            Thread.Sleep(1000);

            IWebElement pathrez_ = driver.FindElement(By.XPath(pathrez));
    
            string click_soxr = "//*[@id=\"saveBtn\"]";
            IWebElement click_soxr_ = driver.FindElement(By.XPath(pathrez));
            click_soxr_.Click();

            string messageobnov = "//*[@id=\"message\"]";
            IWebElement messageobnov_ = driver.FindElement(By.XPath(messageobnov));

             click_soxr_.Click();

            click_soxr_.Click();


            Assert.True(messageobnov_.Displayed);
            driver.Close();
        }


        //        работу с пустыми или неполными значениями;
        [Theory]
        [InlineData("//*[@id=\"notesList\"]/li", "//*[@id=\"shareBtn\"]")]

        public void nepoln_destv_elementstartpageTest(string path, string pathrez)   //        повторные действия;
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

            IWebElement newelim_ = driver.FindElement(By.XPath(path));
            newelim_.Click();
            Thread.Sleep(1000);

            IWebElement pathrez_ = driver.FindElement(By.XPath(pathrez));

            string click_soxr = "//*[@id=\"saveBtn\"]";
            IWebElement click_soxr_ = driver.FindElement(By.XPath(pathrez));
            click_soxr_.Click();

            string messageobnov = "//*[@id=\"message\"]";
            IWebElement messageobnov_ = driver.FindElement(By.XPath(messageobnov));
            kudapisatin_.Clear();
            click_soxr_.Click();

            click_soxr_.Click();


            Assert.True(messageobnov_.Displayed);
            driver.Close();
        }
        [Theory]
        [InlineData("//*[@id=\"notesList\"]/li", "//*[@id=\"shareBtn\"]")]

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

            IWebElement newelim_ = driver.FindElement(By.XPath(path));
            newelim_.Click();
            Thread.Sleep(1000);
 string ZAKRIT = "//*[@id=\"message\"]/button";
             IWebElement ZAKRIT_ = driver.FindElement(By.XPath(ZAKRIT));
            ZAKRIT_.Click();

            kudapisat_.Clear() ;
            string click_soxr = "//*[@id=\"saveBtn\"]";
            IWebElement click_soxr_ = driver.FindElement(By.XPath(click_soxr));
            click_soxr_.Click();

            
           
            click_soxr_.Click();

            click_soxr_.Click();string messageobnov = "//*[@id=\"message\"]";
            IWebElement messageobnov_ = driver.FindElement(By.XPath(messageobnov));

           
            Thread.Sleep(1000);
            Assert.False(messageobnov_.Displayed);
            driver.Close();
        }
        //        сохранение и обновление информации после выполнения действий.
    }
}
