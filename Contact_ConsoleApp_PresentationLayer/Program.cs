using ContactBusinessLayer;
using System;
using System.Data;


namespace Contact_ConsoleApp_PresentationLayer
{
    internal class Program
    {
        public static void TestFindContactByID(int ID)
        {
            clsContact contact = clsContact.Find(ID);
            if (contact != null)
            {
                Console.WriteLine($"Contact ID   : {contact.ContactID}");
                Console.WriteLine($"First Name   : {contact.FirstName}");
                Console.WriteLine($"Last Name    : {contact.LastName}");
                Console.WriteLine($"Email        : {contact.Email}");
                Console.WriteLine($"Phone        : {contact.Phone}");
                Console.WriteLine($"Address      : {contact.Address}");
                Console.WriteLine($"Date of Birth: {contact.DateOfBirth.ToShortDateString()}");
                Console.WriteLine($"Country ID   : {contact.CountryID}");
                Console.WriteLine($"ImagePath    : {contact.ImagePath}");
            }
            else
            {
                Console.WriteLine($"Contact {ID} not found.");
            }
        }
        static public void TestFindCountryByID(int ID)
        {
            ClsCountry2 country2=ClsCountry2.FindCountryByID(ID);
            if (country2 != null)
            {
                Console.WriteLine($"Country ID   : {country2.CountryID}");
                Console.WriteLine($"Country Name : {country2.CountryName}");
                Console.WriteLine($"Code         : {country2.Code}");
                Console.WriteLine($"PhoneCode    :{country2.PhoneCode}");
            }
            else
            {
                Console.WriteLine($"Country {ID} not found.");
            }
        }
        static public void TestFindCountryByCountryName(string CountryName)
        {
            ClsCountry2 country2 = ClsCountry2.FindCountryByCountryName(CountryName);
            if (country2 != null)
            {
                Console.WriteLine("\n");
                Console.WriteLine($"Country ID   : {country2.CountryID}");
                Console.WriteLine($"Country Name : {country2.CountryName}");
                Console.WriteLine($"Code         : {country2.Code}");
                Console.WriteLine($"PhoneCode    :{country2.PhoneCode}");
            }
            else
            {
                Console.WriteLine($"Country {CountryName} not found.");
            }
        }
        public static void TestAddNewContact()
        {
            clsContact contact = new clsContact();
            contact.FirstName = "John";
            contact.LastName = "Doe";
            contact.Email = "johndoe@me.com";
            contact.Phone = "123-456-7890";
            contact.Address = "123 Main St";
            contact.DateOfBirth = new DateTime(1990, 1, 1);
            contact.CountryID = 1;
            contact.ImagePath = "johndoe.jpg";
            if ( contact.Save() ) {Console.WriteLine($"Contact {contact.ContactID} saved successfully.");}
            else {Console.WriteLine($"Contact {contact.ContactID} failed to save.");}
        }
        public static void TestAddNewCountry()
        {
            ClsCountry2 country2 = new ClsCountry2();
            country2.CountryName = "Ola(SY)";
            country2.Code = "Ol";
            country2.PhoneCode = "963";
            if (country2.Save())
            {
                Console.WriteLine($"country Added successfuly with {country2.CountryID}");
            }
            else
            {
                Console.WriteLine($"Country does not Added");
            }
        }
        
        public static void TestUpdateContact(int ID)
        {
            clsContact contact = clsContact.Find(ID);
            if (contact != null)
            {
                contact.FirstName = "hello";
                contact.LastName = "world";
                contact.Email = "helloworld@me.com";
                contact.Phone = "123-456-7890";
                contact.Address = "123 Main St";
                contact.DateOfBirth = new DateTime(1990, 1, 1);
                contact.CountryID = 1;
                contact.ImagePath = "johndoe.jpg";
                if (contact.Save()) { Console.WriteLine($"Contact {contact.ContactID} updated successfully."); }
                else { Console.WriteLine($"Contact {contact.ContactID} failed to update."); }
            }
            else
            {
                Console.WriteLine($"Contact {ID} not found.");
            }
        }
        public static void TestUpdateCountry(int ID)
        {
            ClsCountry2 country2=  ClsCountry2.FindCountryByID(ID);
            if (country2 !=null)
            {
                country2.CountryName = "ooo";
                country2.Code = "ll";
                country2.PhoneCode = "aa";
                if (country2.Save())
                {
                    Console.WriteLine($"Country with {ID} Updated Successfully");
                }
                else
                {
                    Console.WriteLine($"Country with {ID} is not Update");
                }
            }
        }
       
        
        public static void TestIsContactExists(int ID)
        {
            if (clsContact.IsContactIDExist(ID))
            {
                Console.WriteLine($"Contact {ID} exists.");
            }
            else
            {
                Console.WriteLine($"Contact {ID} does not exist.");
            }
        }
        public static void TestIsCountryExists(int ID)
        {
            if (ClsCountry2.IsExist(ID))
            {
                Console.WriteLine($"country {ID} exists.");
            }
            else
            {
                Console.WriteLine($"country {ID} does not exist.");
            }
        }
        public static void TestDeleteContact(int ID)
        {
            if (clsContact.IsContactIDExist(ID))
            {
                clsContact.DeleteContact(ID);
                Console.WriteLine($"Contact {ID} deleted successfully.");
            }
            else
            {
                Console.WriteLine($"contact {ID} does not deleted");
            }

        }
        public static void TestDeleteCountry(int ID)
        {
            if (ClsCountry2.IsExist(ID))
            {
                ClsCountry2.DeleteCountry(ID);
                Console.WriteLine($"country {ID} deleted successfully.");
            }
            else
            {
                Console.WriteLine($"country {ID} does not deleted");
            }

        }
        public static void TestGetAllContacts()
        {
            DataTable dataTable=clsContact.ListContact();
            foreach (DataRow row in dataTable.Rows)
            {
                Console.WriteLine($"Contact ID   : {row["ContactID"]}");
                Console.WriteLine($"First Name   : {row["FirstName"]}");
                Console.WriteLine($"Last Name    : {row["LastName"]}");
                Console.WriteLine($"Email        : {row["Email"]}");
                Console.WriteLine($"Phone        : {row["Phone"]}");
                Console.WriteLine($"Address      : {row["Address"]}");
                Console.WriteLine($"Date of Birth: {row["DateOfBirth"]}");
                Console.WriteLine($"Country ID   : {row["CountryID"]}");
                Console.WriteLine($"ImagePath    : {row["ImagePath"]}");
                Console.WriteLine("--------------------------------------------------");
            }
        }
        public static void testGetAllCountries()
        {
            DataTable dt = ClsCountry2.GetAllCountries();
            foreach (DataRow row in dt.Rows)
            {
                Console.WriteLine($"CointryID    :  {row["CountryID"]} country Name :  {row["CountryName"]} ode :  {row["Code"]} PhoneCode :{row["PhoneCode"]}" );
            }
        }
        static void Main(string[] args)
        {
            //TestFindContactByID(1);
        
            // TestAddNewContact();
            //TestUpdateContact(26);
            //TestIsContactExists(1);
            //TestDeleteContact(25);
            //TestGetAllContacts();
            //TestFindCountryByID(9);
            //TestFindCountryByCountryName("United States");
            //TestAddNewCountry();
            //TestUpdateCountry(9);
            //TestIsCountryExists(1);
            //TestDeleteCountry(11);
            //testGetAllCountries();
            Console.ReadLine();
        }
    }
}
