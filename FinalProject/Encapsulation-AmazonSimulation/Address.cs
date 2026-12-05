public class Address
    {
        private string _street;
        private string _city;
        private string _stateOrProvence;
        private string _country;

        public Address(string houseNum,string street,string city, string stateOrProvence, string country)
        {
            _street = street;
            _city = city;
            _stateOrProvence = stateOrProvence;
            _country = country;
        }
        public string AllInfo()
        {
            return $"{_street}, {_city},\n{_stateOrProvence}, {_country}";
        }
        public bool IsInUSA()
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