using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOP.relatiionship_class.student_management
{
    internal class Address
    {
        private string commune;
        private string district;
        private string province;
        private string city;

        public Address(string c, string d, string p, string city)
        {
            this.commune = c;
            this.district = d;
            this.province = p;
            this.city = city;
        }
        //auto -implment
        public string Commune
        {
            get { return commune; } 
            set { commune = value; }
        }
        public string District
        {
            get { return district; }
            set { district = value; }
        }
        public string Province
        {
            get { return province; }
            set { province = value; }
        }
        public string City
        {
            get { return city; }
            set { city = value; }
        }
    }
}
