public class Address
    {
        private string _houseNum;
        private string _street;
        private string _city;
        private string _stateOrProvence;
        private string _country;

        public Address(string houseNum,string street,string city, string stateOrProvence, string country)
        {
            _houseNum = houseNum;
            _street = street;
            _city = city;
            _stateOrProvence = stateOrProvence;
            _country = country;
        }
        public string GetCountry()
        {
            return _country;
        }
    }