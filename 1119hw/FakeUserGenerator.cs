using System;
using System.Collections.Generic;

namespace Homework
{
    internal class FakeUserGenerator
    {
        private readonly Random _random;

        private readonly string[] _firstNames =
        {
            "Alex", "Liam", "Noah", "Lucas", "Mason", "Ethan", "Oliver", "Sophia", "Emma", "Mia"
        };

        private readonly string[] _lastNames =
        {
            "Smith", "Johnson", "Brown", "Taylor", "Miller", "Wilson", "Moore", "Davis", "Clark", "Hall"
        };

        private readonly string[] _streets =
        {
            "Oak Street", "Maple Avenue", "Cedar Lane", "Park Road", "Sunset Boulevard", "Main Street"
        };

        private readonly string[] _cities =
        {
            "New York", "London", "Toronto", "Chicago", "Austin", "Seattle"
        };

        private readonly string[] _domains =
        {
            "example.com", "mail.org", "testmail.net", "inbox.io"
        };

        public FakeUserGenerator()
        {
            _random = new Random();
        }

        public FakeUser GenerateUser()
        {
            string firstName = _firstNames[_random.Next(_firstNames.Length)];
            string lastName = _lastNames[_random.Next(_lastNames.Length)];
            string phone = $"+1-{_random.Next(200, 999)}-{_random.Next(100, 999)}-{_random.Next(1000, 9999)}";
            string domain = _domains[_random.Next(_domains.Length)];
            string email = $"{firstName.ToLower()}.{lastName.ToLower()}{_random.Next(10, 999)}@{domain}";
            string address = $"{_random.Next(1, 9999)} {_streets[_random.Next(_streets.Length)]}, {_cities[_random.Next(_cities.Length)]}";

            return new FakeUser(firstName, lastName, phone, email, address);
        }

        public List<FakeUser> GenerateUsers(int count)
        {
            List<FakeUser> users = new List<FakeUser>();
            if (count <= 0)
            {
                return users;
            }

            for (int i = 0; i < count; i++)
            {
                users.Add(GenerateUser());
            }

            return users;
        }
    }
}