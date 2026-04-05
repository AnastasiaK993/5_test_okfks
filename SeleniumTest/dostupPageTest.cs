using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SeleniumTest
{
    public class dostupPageTest : IDisposable
    {
            IWebDriver driver = new ChromeDriver();

            public void Dispose()
            {
            driver.Quit();
            }

          
        [Fact]
        public void proverkavozmozhnost_drug__user_Test()
        {
            driver.Url = "https://test.webmx.ru/";

            string loginTBox = "//*[@id=\"authUsername\"]";
            string passTBox = "//*[@id=\"authPassword\"]";
            string submitBtn = "//*[@id=\"authSubmit\"]";
            string deleteBtn = "//*[@id=\"deleteBtn\"]";
            string exitBtn = "//*[@id=\"logoutBtn\"]";

            string loginInput = "loginlogin1123";
            string passInput = "loginlogin1123";
            string loginSecondInput = "Loginco";
            string passSecondInput = "Loginco";
            string titleInput = "titleInput";
            string contentInput = "contentInput";


            string titleTBox = "//*[@id=\"noteTitle\"]";
            string contentTBox = "//*[@id=\"noteContent\"]";
            string saveBtn = "//*[@id=\"saveBtn\"]";

       
            IWebElement login = driver.FindElement(By.XPath(loginTBox));
            IWebElement password = driver.FindElement(By.XPath(passTBox));
            IWebElement autobtn = driver.FindElement(By.XPath(submitBtn));

            login.SendKeys(loginInput);
            password.SendKeys(passInput);
            autobtn.Click();

            Thread.Sleep(1000);
            IWebElement title = driver.FindElement(By.XPath(titleTBox));
            IWebElement content = driver.FindElement(By.XPath(contentTBox));
            IWebElement save = driver.FindElement(By.XPath(saveBtn));
            IWebElement exit = driver.FindElement(By.XPath(exitBtn));

            title.SendKeys(titleInput);
            content.SendKeys(contentInput);
            save.Click();

            Thread.Sleep(1000);

            string shareTBox = "//*[@id=\"shareUsername\"]";
            string shareBtn = "//*[@id=\"shareBtn\"]";

            IWebElement shareBoxElement = driver.FindElement(By.XPath(shareTBox));
            IWebElement shareBtnElement = driver.FindElement(By.XPath(shareBtn));

            shareBoxElement.SendKeys(loginSecondInput);
            shareBtnElement.Click();

            Thread.Sleep(1000);
            string removeBtn = "//*[@id=\"sharedUsersList\"]/li/button";
            IWebElement removeBtnElement = driver.FindElement(By.XPath(removeBtn));
            
            Thread.Sleep(1000);
            exit.Click();

            Thread.Sleep(1000);
            login.Clear();
            password.Clear();
            login.SendKeys(loginSecondInput);
            password.SendKeys(passSecondInput);
            autobtn.Click();

            Thread.Sleep(1000);
            string listItem = "//*[@id=\"notesList\"]/li";

            IWebElement listElement = driver.FindElement(By.XPath(listItem));
            listElement.Click();

            IWebElement deleteElement = driver.FindElement(By.XPath(deleteBtn));
            Assert.False(deleteElement.Enabled);//что кнопка для друга неактивна

            
            driver.Close();
        }
        [Fact]
        public void proverkavo_zmozhnost_drug_user_Test()
        {
            driver.Url = "https://test.webmx.ru/";

            string loginTBox = "//*[@id=\"authUsername\"]";
            string passTBox = "//*[@id=\"authPassword\"]";
            string submitBtn = "//*[@id=\"authSubmit\"]";
            string deleteBtn = "//*[@id=\"deleteBtn\"]";
            string exitBtn = "//*[@id=\"logoutBtn\"]";

            string loginInput = "loginlogin1123";
            string passInput = "loginlogin1123";
            string loginSecondInput = "Loginco";
            string passSecondInput = "Loginco";
            string titleInput = "titleInput";
            string contentInput = "contentInput";
            

            string titleTBox = "//*[@id=\"noteTitle\"]";
            string contentTBox = "//*[@id=\"noteContent\"]";
            string saveBtn = "//*[@id=\"saveBtn\"]";

string newTitleInput = "cooolnewtitle";
            string expected = "cooolnewtitle";

            IWebElement login = driver.FindElement(By.XPath(loginTBox));
            IWebElement password = driver.FindElement(By.XPath(passTBox));
            IWebElement autobtn = driver.FindElement(By.XPath(submitBtn));

            login.SendKeys(loginInput);
            password.SendKeys(passInput);
            autobtn.Click();

            Thread.Sleep(1000);
            IWebElement title = driver.FindElement(By.XPath(titleTBox));
            IWebElement content = driver.FindElement(By.XPath(contentTBox));
            IWebElement save = driver.FindElement(By.XPath(saveBtn));
            IWebElement exit = driver.FindElement(By.XPath(exitBtn));

            title.SendKeys(titleInput);
            content.SendKeys(contentInput);
            save.Click();

            Thread.Sleep(1000);

            string shareTBox = "//*[@id=\"shareUsername\"]";
            string shareBtn = "//*[@id=\"shareBtn\"]";

            IWebElement shareBoxElement = driver.FindElement(By.XPath(shareTBox));
            IWebElement shareBtnElement = driver.FindElement(By.XPath(shareBtn));

            shareBoxElement.SendKeys(loginSecondInput);
            shareBtnElement.Click();

            Thread.Sleep(1000);
            string removeBtn = "//*[@id=\"sharedUsersList\"]/li/button";
            IWebElement removeBtnElement = driver.FindElement(By.XPath(removeBtn));
           
            Thread.Sleep(1000);
            exit.Click();

            Thread.Sleep(1000);
            login.Clear();
            password.Clear();
            login.SendKeys(loginSecondInput);
            password.SendKeys(passSecondInput);
            autobtn.Click();

            Thread.Sleep(1000);
            string listItem = "//*[@id=\"notesList\"]/li";

            IWebElement listElement = driver.FindElement(By.XPath(listItem));
            listElement.Click();

            IWebElement deleteElement = driver.FindElement(By.XPath(deleteBtn));
         
            title.Clear();
            title.SendKeys(newTitleInput);
            save.Click();

            Thread.Sleep(1000);
            exit.Click();

            Thread.Sleep(1000);
            login.Clear();
            password.Clear();
            login.SendKeys(loginInput);
            password.SendKeys(passInput);
            autobtn.Click();

            Thread.Sleep(1000);
            string newListItem = "//*[@id=\"notesList\"]/li/strong";

            IWebElement newItemElement = driver.FindElement(By.XPath(newListItem));

            Assert.Equal(expected, newItemElement.Text);//друг может редактировать и текст меняется
            driver.Close();
        }
    }
    }


