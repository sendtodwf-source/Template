public class Address
    {
        private string _street;
        private string _city;
        private string _stateOrProvence;
        private string _country;

        public Address(string houseNum,string street,string city, string stateOrProvence, string country) // Constructor
        {
            _street = street;
            _city = city;
            _stateOrProvence = stateOrProvence;
            _country = country;
        }
        public string AllInfo() // Returns all of the information to display an address
        {
            return $"{_street}, {_city},\n{_stateOrProvence}, {_country}";
        }
        public bool IsInUSA() // Returns a true or false boolean value to indicate if the address is in the USA
        {
            string country = _country;
            bool close = false;

            if (country.ToLower() == "usa")
            {
                close = true;
            }
            else
            {
                close = false;
            }
            return close;
        }
    }