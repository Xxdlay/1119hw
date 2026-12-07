namespace Homework
{
    internal class FakeUser
    {
        private string _firstName;
        private string _lastName;
        private string _phone;
        private string _email;
        private string _address;

        public string FirstName
        {
            get { return _firstName; }
            set { _firstName = value; }
        }

        public string LastName
        {
            get { return _lastName; }
            set { _lastName = value; }
        }

        public string Phone
        {
            get { return _phone; }
            set { _phone = value; }
        }

        public string Email
        {
            get { return _email; }
            set { _email = value; }
        }

        public string Address
        {
            get { return _address; }
            set { _address = value; }
        }

        public FakeUser()
        {
        }

        public FakeUser(string firstName, string lastName, string phone, string email, string address)
        {
            _firstName = firstName;
            _lastName = lastName;
            _phone = phone;
            _email = email;
            _address = address;
        }

        public override string ToString()
        {
            return $"Name:    {_firstName} {_lastName}\n" +
                   $"Phone:   {_phone}\n" +
                   $"Email:   {_email}\n" +
                   $"Address: {_address}";
        }
    }
}