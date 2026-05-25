using System;
using System.Data;
using System.Xml.Linq;
using ContactsDataAccessLayer;

namespace ContactBusinessLayer
{
    public class clsContact
    {
        public int ContactID { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Email { get; set; }
        public string Phone { get; set; }
        public string Address { get; set; }
        public DateTime DateOfBirth { get; set; }
        public int CountryID { get; set; }
        public string ImagePath { get; set; }
        public enum enMode { Update, AddNew }
        enMode Mode;
        private clsContact(int contactID, string firstName, string lastName, string email, string phone, string address, DateTime dateOfBirth,
            int countryID, string imagePath)
        {
            ContactID = contactID;  
            FirstName = firstName;
            LastName = lastName;
            Email = email;
            Phone = phone;
            Address = address;
            DateOfBirth = dateOfBirth;
            CountryID = countryID;
            ImagePath = imagePath;
            Mode = enMode.Update;
        }
        public clsContact()
        {
            Mode = enMode.AddNew;
            this.ContactID = -1;
            this.FirstName = "";
            this.LastName = "";
            this.Email = "";
            this.Phone = "";
            this.Address = "";
            this.DateOfBirth = DateTime.Now;
            this.CountryID = -1;
            this.ImagePath = "";
        }
        private bool _AddNewContact()
        {
            this.ContactID= clsContactDataAccess.AddNewContact(this.FirstName, this.LastName, this.Email,
                this.Phone, this.Address,this.DateOfBirth,this.CountryID, this.ImagePath);
           return (this.ContactID > 0);
        }
        private bool _UpdateContact()
        {
            return clsContactDataAccess.UpdateContactByID(this.ContactID, this.FirstName, this.LastName, this.Email,
                this.Phone, this.Address, this.DateOfBirth, this.CountryID, this.ImagePath);
        }
        public static clsContact Find(int ID)
        {
           string FirstName = "", LastName = "", Email = "", Phone = "", Address = "", ImagePath = "";
            DateTime DateOfBirth = DateTime.Now;
            int CountryID = 0;
            if (clsContactDataAccess.FindContactByID(ID, ref FirstName, ref LastName, ref Email, ref Phone, ref Address,
                ref DateOfBirth, ref CountryID, ref ImagePath))
            {
                return new clsContact(ID, FirstName, LastName, Email, Phone, Address, DateOfBirth, CountryID, ImagePath);
            }
            else
            {
                return null;
            }
        }
        public bool Save()
        {
            switch(Mode)
            {
                case enMode.AddNew:
                    if (_AddNewContact())
                    {
                        Mode = enMode.Update;
                        return true;
                    }
                    else
                    {
                         return false;
                    }
                case enMode.Update:
                        return _UpdateContact();
                default:
                    return false;
            }
        }
        public static bool IsContactIDExist(int ID)
        {
            return clsContactDataAccess.IsExist(ID);
        }
        public static bool DeleteContact(int ID)
        {
            return clsContactDataAccess.DeleteContactByID(ID);
        }
        public static DataTable ListContact()
        {
            return clsContactDataAccess.ListContact();
        }
    }
}
