using System;
using System.Data;
using ContactsDataAccessLayer;

namespace ContactBusinessLayer
{
    public class ClsCountry2
    {
        public  int CountryID { get; set; }
        public  string CountryName { get; set; }
        public string Code { get; set; }
        public string PhoneCode { get; set; }
        enum enMode { AddNew, Update };
        enMode Mode;
        public ClsCountry2()
        {
            this.CountryID = 0;
            this.CountryName = string.Empty;
            this.Code = "";
            this.PhoneCode = "";
        }
        private ClsCountry2(int CountryID,string CountryName,string Code,string PhoneCode)
        {
            this.CountryID = CountryID;
            this.CountryName = CountryName;
            this.Code = Code;
            this.PhoneCode = PhoneCode;
            Mode = enMode.Update;
        }
        public static ClsCountry2 FindCountryByID(int ID)
        {
           string CountryName = "",Code="",PhoneCode="";
            if (ClsCountryDataAccess2.FindCountryByID(ID, ref CountryName,ref Code,ref PhoneCode))
            {
                return new ClsCountry2(ID, CountryName,Code,PhoneCode);
            }
            else
            {
                return null;
            }
        }
        public static ClsCountry2 FindCountryByCountryName(string CountryName)
        {
            int CountryID = -1;
            string Code = "", PhoneCode = "";
            if (ClsCountryDataAccess2.FindCountryByCountryName(CountryName, ref CountryID,ref Code,ref PhoneCode))
            {
                return new ClsCountry2( CountryID, CountryName,Code,PhoneCode);
            }
            else
            {
                return null;
            }
        }
       
        private bool _AddNewCountry()
        {
            this.CountryID = ClsCountryDataAccess2.AddNewCountry(this.CountryName,this.Code,this.PhoneCode);
            return this.CountryID > 0;
        }
        private bool _UpdateCountry()
        {
            return ClsCountryDataAccess2.UpdateCountryByID(this.CountryID,this.CountryName,this.Code,this.PhoneCode);
        }
        public static bool IsExist(int ID)
        {
            return ClsCountryDataAccess2.IsExist(ID);
        }
        public  bool Save()
        {
            switch(Mode)
            {
                case enMode.AddNew:
                    if (_AddNewCountry())
                    {
                        Mode = enMode.Update;
                        return true;
                    }
                    else
                    {
                        return false;
                    }
                case enMode.Update:

                    return _UpdateCountry();
                default: return false;
            }
        }
        public static bool DeleteCountry(int ID)
        {
            return ClsCountryDataAccess2.DeleteCountry(ID);
        }
        public static DataTable GetAllCountries()
        {
            return ClsCountryDataAccess2.GetAllCountries();
        }
    }
}



















