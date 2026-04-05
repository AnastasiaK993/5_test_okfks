using OpenQA.Selenium.Chrome;
using OpenQA.Selenium;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SeleniumTest
{
    public class blockSooIandbacksooPageTest : IDisposable
    { 
        
            IWebDriver driver = new ChromeDriver();

            public void Dispose()
            {
            driver.Quit();
            }

            [Fact]
            public void sooerror_goodsoo_Test()
            {
            driver.Url = "https://test.webmx.ru/";

                string loginTBox = "//*[@id=\"authUsername\"]";
                string passTBox = "//*[@id=\"authPassword\"]";
                string submitBtn = "//*[@id=\"authSubmit\"]";
                string deleteBtn = "//*[@id=\"deleteBtn\"]";
                string exitBtn = "//*[@id=\"logoutBtn\"]";

              
                string falseLoginInput = "esrdfgh";
                string falsePassInput = "wazsexdcfgfghjklghj";
                string titleInput = "title";
                string contentInput = "content";


                string titleTBox = "//*[@id=\"noteTitle\"]";
                string contentTBox = "//*[@id=\"noteContent\"]";
                string saveBtn = "//*[@id=\"saveBtn\"]";

                string falseLoginText = "Неверный логин или пароль.";
 
  string loginInput = "Loginco";
                string passInput = "Loginco";
                IWebElement login = driver.FindElement(By.XPath(loginTBox));
                IWebElement password = driver.FindElement(By.XPath(passTBox));
                IWebElement autobtn = driver.FindElement(By.XPath(submitBtn));

            login.SendKeys(falseLoginInput);
            password.SendKeys(falsePassInput);
            autobtn.Click();

                Thread.Sleep(1000);
                string loginMessagee = "//*[@id=\"message\"]/span";
                IWebElement loginMessage= driver.FindElement(By.XPath(loginMessagee));

                Assert.Equal(falseLoginText, loginMessage.Text);

            driver.Close();
            }
        [Fact]
        public void sooerror_goodsoo__Test()
        {
            driver.Url = "https://test.webmx.ru/";

            string loginTBox = "//*[@id=\"authUsername\"]";
            string passTBox = "//*[@id=\"authPassword\"]";
            string submitBtn = "//*[@id=\"authSubmit\"]";
            string deleteBtn = "//*[@id=\"deleteBtn\"]";
            string exitBtn = "//*[@id=\"logoutBtn\"]";


            string falseLoginInput = "esrdfgh";
            string falsePassInput = "wazsexdcfgfghjklghj";
            string titleInput = "title";
            string contentInput = "content";
            string newTitleInput = "cooolnewtitle";

            string titleTBox = "//*[@id=\"noteTitle\"]";
            string contentTBox = "//*[@id=\"noteContent\"]";
            string saveBtn = "//*[@id=\"saveBtn\"]";

            string saveNoteText = "Заметка создана.";
            string editNoteText = "Заметка обновлена.";
            string deleteNoteText = "Заметка удалена.";
            string loginInput = "Loginco";
            string passInput = "Loginco";
            IWebElement login = driver.FindElement(By.XPath(loginTBox));
            IWebElement password = driver.FindElement(By.XPath(passTBox));
            IWebElement autobtn = driver.FindElement(By.XPath(submitBtn));

            login.SendKeys(falseLoginInput);
            password.SendKeys(falsePassInput);
            autobtn.Click();

            Thread.Sleep(1000);
            string loginMessagee = "//*[@id=\"message\"]/span";
            IWebElement loginMessage = driver.FindElement(By.XPath(loginMessagee));

           
            login.Clear();
            password.Clear();
            login.SendKeys(loginInput);
            password.SendKeys(passInput);
            autobtn.Click();

            Thread.Sleep(1000);

            IWebElement title = driver.FindElement(By.XPath(titleTBox));
            IWebElement content = driver.FindElement(By.XPath(contentTBox));
            IWebElement save = driver.FindElement(By.XPath(saveBtn));

            title.SendKeys(titleInput);
            content.SendKeys(contentInput);
            save.Click();

            Thread.Sleep(1000);

            Thread.Sleep(1000);

            string saveNoteMessage = "//*[@id=\"message\"]/span";
            IWebElement saveNoteElement = driver.FindElement(By.XPath(saveNoteMessage));

            Assert.Equal(saveNoteText, saveNoteElement.Text);

            driver.Close();
        }
        [Fact]
        public void sooerror_goodsoo___Test()
        {
            driver.Url = "https://test.webmx.ru/";

            string loginTBox = "//*[@id=\"authUsername\"]";
            string passTBox = "//*[@id=\"authPassword\"]";
            string submitBtn = "//*[@id=\"authSubmit\"]";
            string deleteBtn = "//*[@id=\"deleteBtn\"]";
            string exitBtn = "//*[@id=\"logoutBtn\"]";


            string falseLoginInput = "esrdfgh";
            string falsePassInput = "wazsexdcfgfghjklghj";
            string titleInput = "title";
            string contentInput = "content";
            string newTitleInput = "cooolnewtitle";

            string titleTBox = "//*[@id=\"noteTitle\"]";
            string contentTBox = "//*[@id=\"noteContent\"]";
            string saveBtn = "//*[@id=\"saveBtn\"]";

            string falseLoginText = "Неверный логин или пароль.";
            string saveNoteText = "Заметка создана.";
            string editNoteText = "Заметка обновлена.";
            string deleteNoteText = "Заметка удалена.";
            string loginInput = "Loginco";
            string passInput = "Loginco";
            IWebElement login = driver.FindElement(By.XPath(loginTBox));
            IWebElement password = driver.FindElement(By.XPath(passTBox));
            IWebElement autobtn = driver.FindElement(By.XPath(submitBtn));

            login.SendKeys(falseLoginInput);
            password.SendKeys(falsePassInput);
            autobtn.Click();

            Thread.Sleep(1000);
            string loginMessagee = "//*[@id=\"message\"]/span";
            IWebElement loginMessage = driver.FindElement(By.XPath(loginMessagee));

            Assert.Equal(falseLoginText, loginMessage.Text);

            login.Clear();
            password.Clear();
            login.SendKeys(loginInput);
            password.SendKeys(passInput);
            autobtn.Click();

            Thread.Sleep(1000);

            IWebElement title = driver.FindElement(By.XPath(titleTBox));
            IWebElement content = driver.FindElement(By.XPath(contentTBox));
            IWebElement save = driver.FindElement(By.XPath(saveBtn));

            title.SendKeys(titleInput);
            content.SendKeys(contentInput);
            save.Click();

            Thread.Sleep(1000);

            Thread.Sleep(1000);

            string saveNoteMessage = "//*[@id=\"message\"]/span";
            IWebElement saveNoteElement = driver.FindElement(By.XPath(saveNoteMessage));

          
            title.SendKeys(newTitleInput);
            content.SendKeys(contentInput);
            save.Click();

            Thread.Sleep(1000);

            string editNoteMessage = "//*[@id=\"message\"]/span";
            IWebElement editNoteElement = driver.FindElement(By.XPath(editNoteMessage));

           
            Thread.Sleep(1000);

            IWebElement deleteElement = driver.FindElement(By.XPath(deleteBtn));
            deleteElement.Click();
            driver.SwitchTo().Alert().Accept();

            Thread.Sleep(1000);

            string deleteMessage = "//*[@id=\"message\"]/span";
            IWebElement deleteNoteElement = driver.FindElement(By.XPath(deleteMessage));
            Assert.Equal(deleteNoteText, deleteNoteElement.Text);
            driver.Close();
        }
    }
    }

    //наличие сообщений об успешном выполнении операций;
    //наличие сообщений об ошибках;
    //понятность и однозначность сообщений;
    //корректность реакции интерфейса на подтверждение или отмену действий.

