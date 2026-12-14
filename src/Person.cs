namespace TrpoLab
{
    class Person
    {
        protected string lastName;
        protected string firstName;
        protected string middleName;

        public Person(string lastName, string firstName,
            string middleName)
        {
            this.lastName = lastName;
            this.firstName = firstName;
            this.middleName = middleName;
        }

        // Возвращает полное имя: фамилия, имя, отчество
        public string GetFIO()
        {
            return lastName + " " + firstName + " " + middleName;
        }
    }
}
