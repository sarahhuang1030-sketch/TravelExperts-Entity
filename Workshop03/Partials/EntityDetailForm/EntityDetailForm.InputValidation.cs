using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Workshop03
{
    public partial class EntityDetailForm
    {
        //A method to check values from agent fields and throws error if any requirements arn't met
        private void ValidateAgentFields(Dictionary<string, object> values)
        {
            //Validate First Name
            if (values["AgtFirstName"].ToString() == "")
            {
                throw new Exception("First Name is a required field.");
            }
            //Validate Last Name
            if (values["AgtLastName"].ToString() == "")
            {
                throw new Exception("Last Name is a required field.");
            }
            //Validate Phone 
            if (values["AgtBusPhone"].ToString() == "")
            {
                throw new Exception("business Phone is a required field.");
            }
            string phonePattern = @"^\(\d{3}\) \d{3}-\d{4}$";
            Match p = Regex.Match(values["AgtBusPhone"].ToString(), phonePattern);
            if (!p.Success)
            {
                throw new Exception("Business Phone is not valid.\nFormat: (XXX) XXX-XXXX");
            }
            //Validate Email 
            if (values["AgtEmail"].ToString() == "")
            {
                throw new Exception("Email is a required field.");
            }
            string emailPattern = @"^[a-zA-Z0-9._%+-]+@[a-zA-Z0-9.-]+\.[a-zA-Z]{2,}$";
            Match e = Regex.Match(values["AgtEmail"].ToString(), emailPattern);
            if (!e.Success)
            {
                throw new Exception("Email is not valid.");
            }
            //Validate Position
            if (values["AgtPosition"] == null)
            {
                throw new Exception("Position is a requred field.");
            }
        }

        //A method to check values from supplier fields and throws error if any requirements arn't met
        private void ValidateSupplierFields(Dictionary<string, object> values)
        {
            //Validate supplier name
            if (values["SupName"].ToString() == "")
            {
                throw new Exception("Supplier Name is a required field.");
            }
        }

        //a method to check values for package fields and throws error if any requirements aren't met
        private void ValidatePackageFields(Dictionary<string, object> values)
        {

            //Validate Package Name
            string pkg = values["PkgName"].ToString().Trim();
            if (string.IsNullOrWhiteSpace(pkg) || !System.Text.RegularExpressions.Regex.IsMatch(pkg, @"^[A-Za-z\s]+$"))
            {
                throw new Exception("Package Name is required and must contain only letters and spaces.");
            }

            //validate start date
            if (!DateTime.TryParse(values["PkgStartDate"]?.ToString(), out DateTime startDate))
            {
                throw new Exception("Package Start Date is required and must be a valid date.");
            }

            //validate end date
            if (!DateTime.TryParse(values["PkgEndDate"]?.ToString(), out DateTime endDate))
            {
                throw new Exception("Package End Date is required and must be a valid date.");
            }

            // validate that End date must not be earlier than start date
            if (endDate < startDate)
            {
                throw new Exception("Package End Date cannot be earlier than Package Start Date.");
            }

            // Validate Base Price
            string basePriceStr = values["PkgBasePrice"]?.ToString().Trim() ?? "";
            if (string.IsNullOrWhiteSpace(basePriceStr) ||
                !decimal.TryParse(basePriceStr, NumberStyles.Currency, CultureInfo.CurrentCulture, out decimal basePrice) ||
                basePrice < 0)
            {
                throw new Exception("Base Price is required and must be a valid positive number.");
            }

            // Validate Agency Commission
            string commissionStr = values["PkgAgencyCommission"]?.ToString().Trim() ?? "";
            if (string.IsNullOrWhiteSpace(commissionStr) ||
                !decimal.TryParse(commissionStr, NumberStyles.Currency, CultureInfo.CurrentCulture, out decimal commission) ||
                commission < 0)
            {
                throw new Exception("Agency Commission is required and must be a valid positive number.");
            }

            //validate to make sure that the commission is not greater than the base price
            if (commission > basePrice)
            {
                throw new Exception("Agency Commission cannot be greater than the Base Price.");
            }


            //validate description
            if (string.IsNullOrWhiteSpace(values["PkgDesc"].ToString()))
            {
                throw new Exception("Package Description is a required field.");
            }

        }

        private void ValidateProductFields(Dictionary<string, object> values)
        {
            //Validate product name
            string prod = values["ProdName"].ToString().Trim();
            if (string.IsNullOrWhiteSpace(prod) || !System.Text.RegularExpressions.Regex.IsMatch(prod, @"^[A-Za-z\s]+$"))
            {
                throw new Exception("Product Name is required and must contain only letters and spaces.");
            }
        }

        private void ValidateAgencyFields(Dictionary<string, object> values)
        {
            //Validate address
            string address = values["AgncyAddress"].ToString().Trim();
            if (string.IsNullOrWhiteSpace(address) || !System.Text.RegularExpressions.Regex.IsMatch(address, @"^[A-Za-z0-9\s]+$"))
            {
                throw new Exception("Address is required and must contain only number, letters and spaces.");
            }
            //Validate city
            string city = values["AgncyCity"].ToString().Trim();
            if (string.IsNullOrWhiteSpace(city) || !System.Text.RegularExpressions.Regex.IsMatch(city, @"^[A-Za-z\s]+$"))
            {
                throw new Exception("City is required and must contain only letters and spaces.");
            }
            //Validate province
            string prov = values["AgncyProv"].ToString().Trim();
            if (string.IsNullOrWhiteSpace(prov) || !System.Text.RegularExpressions.Regex.IsMatch(prov, @"^[A-Za-z\s]+$"))
            {
                throw new Exception("Province is required and must contain only letters and spaces.");
            }
            //Validate country
            string country = values["AgncyCountry"].ToString().Trim();
            if (string.IsNullOrWhiteSpace(country) || !System.Text.RegularExpressions.Regex.IsMatch(country, @"^[A-Za-z\s]+$"))
            {
                throw new Exception("Country is required and must contain only letters and spaces.");
            }

            //Validate Phone 
            if (string.IsNullOrWhiteSpace(values["AgncyPhone"].ToString()))
            {
                throw new Exception("Phone Number is a required field.");
            }
            string phonePattern = @"^\(\d{3}\) \d{3}-\d{4}$";
            Match p = Regex.Match(values["AgncyPhone"].ToString(), phonePattern);
            if (!p.Success)
            {
                throw new Exception("Phone Number is not valid.\nFormat: (XXX) XXX-XXXX");
            }
            //Validate Fax 
            if (string.IsNullOrWhiteSpace(values["AgncyFax"].ToString()))
            {
                throw new Exception("Fax Number is a required field.");
            }
            string faxPattern = @"^\(\d{3}\) \d{3}-\d{4}$";
            Match f = Regex.Match(values["AgncyFax"].ToString(), faxPattern);
            if (!f.Success)
            {
                throw new Exception("Fax Number is not valid.\nFormat: (XXX) XXX-XXXX");
            }

            //validate postal code
            string postal = values["AgncyPostal"].ToString().Trim();
            if (string.IsNullOrWhiteSpace(country) || !System.Text.RegularExpressions.Regex.IsMatch(postal, @"^[A-Za-z]\d[A-Za-z][ ]?\d[A-Za-z]\d$"))
            {
                throw new Exception("Postal Code is required and must be in the format A1A 1A1.");
            }
        }
    }
}
