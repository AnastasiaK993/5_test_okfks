using OpenQA.Selenium.Chrome;
using OpenQA.Selenium;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Win32;

namespace SeleniumTest
{
    public class lokalPageTest : IDisposable
    {


       

        IWebDriver driver = new ChromeDriver();
        public void Dispose()
        {
            driver.Quit();
        }


        [Fact]
        public void elementstartpageTest()    //        сценарии входа в систему;
        {
            driver.Url = "https://test.webmx.ru/";

            string registr = "//*[@id=\"registerTab\"]";

            IWebElement registr_click = driver.FindElement(By.XPath(registr));
            registr_click.Click();

            string input_log = "//*[@id=\"authUsername\"]";
            string input_parol = "//*[@id=\"authPassword\"]";

            string log = "loginlogin";
            string par = "parolparol";

            IWebElement text_log = driver.FindElement(By.XPath(input_log));
            IWebElement text_parol = driver.FindElement(By.XPath(input_parol));


            text_log.SendKeys(log);
            text_parol.SendKeys(par);
            Thread.Sleep(1000);
            string but_vhod = "//*[@id=\"authSubmit\"]";
            IWebElement buttonelement = driver.FindElement(By.XPath(but_vhod));


            Assert.True(buttonelement.Displayed);//если есть, значит новый пользователь создался и он перешел
            driver.Close();
        }
        [Fact]
        public void vhod_elementstartpageTest()    //        сценарии входа в систему;
        {
            driver.Url = "https://test.webmx.ru/";

            string registr = "//*[@id=\"registerTab\"]";

            IWebElement registr_click = driver.FindElement(By.XPath(registr));
            registr_click.Click();
            Thread.Sleep(1000);
            string input_log = "//*[@id=\"authUsername\"]";
            string input_parol = "//*[@id=\"authPassword\"]";

            string log = "loginlogin1434tyj35";
            string par = "loginlogin134tyj35";

            IWebElement text_log = driver.FindElement(By.XPath(input_log));
            IWebElement text_parol = driver.FindElement(By.XPath(input_parol));


            text_log.SendKeys(log);
            text_parol.SendKeys(par);
            Thread.Sleep(1000);
            string but_vhod = "//*[@id=\"authSubmit\"]";

            IWebElement buttonelement = driver.FindElement(By.XPath(but_vhod));
            buttonelement.Click();
            Thread.Sleep(1000);
            string sooprivhode = "//*[@id=\"authSubmit\"]";
            IWebElement soosuh = driver.FindElement(By.XPath(sooprivhode));
            Assert.True(soosuh.Displayed);//если есть, значит новый пользователь создался и он перешел
            driver.Close();
        }
        string loginzhivyzhe = "//*[@id=\"message\"]/span";

        [Fact]
        public void vihod_elementstartpageTest()      //        сценарии завершения работы пользователя;//изменение состояния приложения после успешной авторизации.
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
            IWebElement vihod_btn = driver.FindElement(By.XPath(vihod_btn_path));
            vihod_btn.Click();
            Thread.Sleep(1000);
            string soo_vihod = "//*[@id=\"message\"]/span";

            IWebElement soo_vihod_el = driver.FindElement(By.XPath(soo_vihod));
            
          
            Assert.True(soo_vihod_el.Displayed);//если есть, значит новый пользователь создался и он вышел перешел
            driver.Close();
        }
    
     [Fact]
        public void vhod_inlive_polzov_elementstartpageTest()     //        реакцию интерфейса на ошибочные действия;
        {
            driver.Url = "https://test.webmx.ru/";

            string registr = "//*[@id=\"registerTab\"]";

            IWebElement registr_click = driver.FindElement(By.XPath(registr));
            registr_click.Click();
            Thread.Sleep(1000);
            string input_log = "//*[@id=\"authUsername\"]";
            string input_parol = "//*[@id=\"authPassword\"]";

            string log = "loginlogin143435";
            string par = "loginlogin134435";

            IWebElement text_log = driver.FindElement(By.XPath(input_log));
            IWebElement text_parol = driver.FindElement(By.XPath(input_parol));


            text_log.SendKeys(log);
            text_parol.SendKeys(par);
            Thread.Sleep(1000);
            string but_vhod = "//*[@id=\"authSubmit\"]";

            IWebElement buttonelement = driver.FindElement(By.XPath(but_vhod));
            buttonelement.Click();
            Thread.Sleep(1000);
            string sooprivhode = "//*[@id=\"message\"]/span";
            IWebElement soosuh = driver.FindElement(By.XPath(sooprivhode));
            Assert.True(soosuh.Displayed);//если есть, значит новый пользователь создался и он перешел
            driver.Close();
        }

       
}
    }
