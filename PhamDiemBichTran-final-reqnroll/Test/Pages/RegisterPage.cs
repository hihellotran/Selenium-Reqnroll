using OpenQA.Selenium;
using Core.UI;
using Services.Model.UI; 
namespace Test.Pages
{
    public class RegisterPage
    {
        private WebObject _firstNameInput = new WebObject(By.Id("firstName"), "First Name Input");
        private WebObject _lastNameInput = new WebObject(By.Id("lastName"), "Last Name Input");
        private WebObject _emailInput = new WebObject(By.Id("userEmail"), "Email Input");
        private WebObject _genderRadioButton(string gender)
        {
            return new WebObject(By.XPath($"//label[text()='{gender}']"), $"{gender} Radio Button");
        }
        private WebObject _mobileNumberInput = new WebObject(By.Id("userNumber"), "Mobile Number Input");
        private WebObject _subjectsInput = new WebObject(By.Id("subjectsInput"), "Subjects Input");
        private WebObject _dateOfBirthInput = new WebObject(By.Id("dateOfBirthInput"), "Date of Birth Input");
        private WebObject _pictureInput = new WebObject(By.Id("uploadPicture"), "Picture Input");
        private WebObject _hobbiesCheckbox(string hobby)
        {
            return new WebObject(By.XPath($"//label[text()='{hobby}']"), $"{hobby} Checkbox");
        }
        private WebObject _currentAddressInput = new WebObject(By.Id("currentAddress"), "Current Address Input");
        private WebObject _stateDropdown = new WebObject(By.Id("react-select-3-input"), "State Input");
        private WebObject _cityDropdown = new WebObject(By.Id("react-select-4-input"), "City Input");
        private WebObject _submitButton = new WebObject(By.Id("submit"), "Submit Button");
        private WebObject _message = new WebObject(By.Id("example-modal-sizes-title-lg"), "Message");

        public void FillFirstName(string firstName)
        {
            _firstNameInput.WebElement().SendKeys(firstName);
        }
        public void FillLastName(string lastName)
        {
            _lastNameInput.SendKeys(lastName);
        }

        public void FillEmail(string? email)
        {
            if (!string.IsNullOrEmpty(email))
            {
                _emailInput.SendKeys(email);
            }
        }
        public void SelectGender(string gender)
        {
            _genderRadioButton(gender).ClickOnElement();

        }
        public void FillMobileNumber(string mobileNumber)
        {
            _mobileNumberInput.SendKeys(mobileNumber);

        }
        public void SelectSubjects(params string[] subjects)
        {
            foreach (string subject in subjects)
            {
                PickSubject(subject);
            }
        }

        private void PickSubject(string subject)
        {
            _subjectsInput.ClickOnElement();
            _subjectsInput.SendKeys(subject);

            var subjectOption = new WebObject(
                By.XPath($"//div[contains(@class,'subjects-auto-complete__option') and normalize-space(text())='{subject}']"),
                $"{subject} Subject Option"
            );

            subjectOption.ClickOnElement();
        }

        public void OpenDatePicker()
        {
            _dateOfBirthInput.ClickOnElement();
        }

        private WebObject _yearDropdown = new(By.ClassName("react-datepicker__year-select"), "Year Dropdown");
        private WebObject _monthDropdown = new(By.ClassName("react-datepicker__month-select"), "Month Dropdown");
        private WebObject DayOption(string day) => new(By.XPath(
            $"//div[contains(@class,'react-datepicker__day') " +
            $"and not(contains(@class,'outside-month')) " +
            $"and text()='{day}']"), $"{day} Day Option");

        public void SelectYear(string year)
        {
            _yearDropdown.ClickOnElement();
            _yearDropdown.SelectByText(year);
        }
        public void SelectMonth(string month)
        {
            _monthDropdown.ClickOnElement();
            _monthDropdown.SelectByText(month);
        }
        public void SelectDay(string day)
        {
            DayOption(day).ClickOnElement();
        }

        public void SelectDate(string? date)
        {
            if (string.IsNullOrWhiteSpace(date))
            {
                return;
            }

            bool isValidDate = DateTime.TryParse(date, out DateTime parsedDate);

            if (!isValidDate)
            {
                return;
            }

            string year = parsedDate.Year.ToString();

            string month = parsedDate.ToString("MMMM");

            string day = parsedDate.Day.ToString();

            OpenDatePicker();

            SelectYear(year);

            SelectMonth(month);

            SelectDay(day);
        }

        public void UploadPicture(string? filePath)
        {
            if (!string.IsNullOrEmpty(filePath))
            {
                string fullPath = Path.GetFullPath(filePath);
                _pictureInput.SendKeys(fullPath);

            }
        }
        public void SelectHobbies(params string[] hobbies)
        {
            foreach (string hobby in hobbies)
            {
                _hobbiesCheckbox(hobby).ClickOnElement();

            }
        }
        public void FillCurrentAddress(string currentAddress)
        {
            _currentAddressInput.SendKeys(currentAddress);

        }

        public void SelectState(string state)
        {
            _stateDropdown.SelectCustomDropdown(state);

        }

        public void SelectCity(string city)
        {
            _cityDropdown.SelectCustomDropdown(city);

        }

        public void ClickSubmit()
        {
            _submitButton.ClickOnElement();
        }

        public bool IsMessageDisplayed(string expectedMessage)
        {
            return _message.ContainsText(expectedMessage);
        }
        public Dictionary<string, string> GetSubmittedData()
        {
            Dictionary<string, string> submittedData = new Dictionary<string, string>();

            var rows = new WebObject(By.XPath("//table/tbody"), "Submitted Data Table").WebElement().FindElements(By.TagName("tr"));

            foreach (var row in rows)
            {
                var cells = row.FindElements(By.TagName("td"));
                if (cells.Count == 2)
                {
                    string key = cells[0].Text.Trim();
                    string value = cells[1].Text.Trim();
                    submittedData[key] = value;
                }
            }

            return submittedData;
        }

        public void RegisterUser(RegisterUser user)
        {
            FillFirstName(user.FirstName);
            FillLastName(user.LastName);
            FillEmail(user.Email);
            SelectGender(user.Gender);
            FillMobileNumber(user.Mobile);

            string dateOfBirth = $"{user.BirthDay} {user.BirthMonth},{user.BirthYear}";
            SelectDate(dateOfBirth);

            SelectSubjects(user.Subject.ToArray());
            SelectHobbies(user.Hobbies.ToArray());

            UploadPicture(user.Picture);
            FillCurrentAddress(user.Address);
            SelectState(user.State);
            SelectCity(user.City);

        }

    }
}