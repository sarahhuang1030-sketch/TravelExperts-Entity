# Dynamic Form System - Team Guide

## 📖 Overview

We're using a **dynamic form system** that automatically generates form fields based on configuration. This means we only need ONE detail form for ALL entities (Packages, Agents, Agencies, Products, Suppliers, etc.).

**Key Benefit:** No more creating separate forms for each entity! Just define the fields, and the system builds the UI automatically.

---

## 📁 File Structure

```
Travel_Experts_App/
├── Util.cs                          # ⭐ Our utility classes
│   ├── FormField                    # Field configuration class
│   ├── FieldType                    # Enum for field types
│   ├── DynamicFormBuilder          # Builds forms dynamically
│   └── EntityFieldConfigurations   # Field configs for each entity
├── DashboardForm.cs                # Dashboard with clickable cards
├── EntityDetailForm.cs             # Master-detail form (works for all entities)
└── RoundedPanel.cs                 # Custom rounded panel control
```

---

## 🎯 How It Works

### The Flow:

```
User clicks "Packages" card
        ↓
DashboardForm.OpenEntityDetail("packages")
        ↓
new EntityDetailForm("packages")
        ↓
EntityDetailForm.InitializeForEntity("packages")
        ↓
DynamicFormBuilder.BuildForm(GetPackageFields())
        ↓
Form displays with all Package fields!
```

### Visual Example:

**Click "Packages" card** → Shows Package fields (Name, Start Date, End Date, Price, etc.)

**Click "Agents" card** → Shows Agent fields (First Name, Last Name, Email, Phone, etc.)

**Same form, different fields!**

---

## 🛠️ Using Util.cs

### 1. FormField Class

Defines a single form field:

```csharp
public class FormField
{
    public string Label { get; set; }           // What the user sees
    public string PropertyName { get; set; }    // Database column name
    public FieldType Type { get; set; }         // Type of input control
    public bool ReadOnly { get; set; }          // Can user edit?
    public int? MaxLength { get; set; }         // Max characters
    public List<string> DropdownItems { get; set; }  // For dropdowns
}
```

**Example:**
```csharp
new FormField 
{ 
    Label = "Package Name",        // User sees "PACKAGE NAME"
    PropertyName = "PkgName",      // Maps to database column "PkgName"
    Type = FieldType.Text,         // Creates a TextBox
    MaxLength = 50                 // Maximum 50 characters
}
```

### 2. FieldType Enum

Available field types:

| FieldType | Creates | Use For |
|-----------|---------|---------|
| `Text` | TextBox | Names, addresses, single-line text |
| `Number` | TextBox (numeric) | IDs, quantities, whole numbers |
| `Decimal` | TextBox (decimal) | Prices, percentages, money |
| `Date` | DateTimePicker | Dates |
| `Multiline` | TextBox (multi-line) | Descriptions, notes, long text |
| `Dropdown` | ComboBox | Fixed list of options |
| `Email` | TextBox | Email addresses |
| `Phone` | TextBox | Phone numbers |

### 3. DynamicFormBuilder Class

The magic class that builds forms!

**Key Methods:**

```csharp
// Build the entire form
formBuilder.BuildForm(List<FormField> fields);

// Get a single field's value
object value = formBuilder.GetFieldValue("PkgName");

// Set a single field's value
formBuilder.SetFieldValue("PkgName", "Caribbean New Year");

// Get ALL field values as dictionary
Dictionary<string, object> allValues = formBuilder.GetAllValues();

// Set ALL field values from dictionary
formBuilder.SetAllValues(valuesDictionary);

// Clear the entire form
formBuilder.ClearForm();

// Enable/disable all fields
formBuilder.SetFieldsEnabled(false);
```

### 4. EntityFieldConfigurations Class

Pre-configured fields for each entity. **This is where you'll spend most of your time!**

---

## 📝 Common Tasks

### Task 1: Add a New Field to an Existing Entity

**Example:** Add "Discount Percentage" to Packages

1. Open `Util.cs`
2. Find `GetPackageFields()` method
3. Add your new field:

```csharp
public static List<FormField> GetPackageFields()
{
    return new List<FormField>
    {
        new FormField { Label = "Package Name", PropertyName = "PkgName", Type = FieldType.Text, MaxLength = 50 },
        new FormField { Label = "Start Date", PropertyName = "PkgStartDate", Type = FieldType.Date },
        new FormField { Label = "End Date", PropertyName = "PkgEndDate", Type = FieldType.Date },
        new FormField { Label = "Base Price", PropertyName = "PkgBasePrice", Type = FieldType.Decimal },
        new FormField { Label = "Agency Commission", PropertyName = "PkgAgencyCommission", Type = FieldType.Decimal },
        
        // ⭐ ADD THIS LINE:
        new FormField { Label = "Discount %", PropertyName = "PkgDiscountPercent", Type = FieldType.Decimal },
        
        new FormField { Label = "Description", PropertyName = "PkgDesc", Type = FieldType.Multiline, MaxLength = 500 }
    };
}
```

4. Build and run - the field appears automatically!

**Important:** Make sure `PropertyName` matches your database column name exactly!

---

### Task 2: Create Fields for a New Entity

**Example:** Add Product-Supplier fields

1. Open `Util.cs`
2. Add a new method in `EntityFieldConfigurations`:

```csharp
public static List<FormField> GetProductSupplierFields()
{
    return new List<FormField>
    {
        new FormField 
        { 
            Label = "Product", 
            PropertyName = "ProductId", 
            Type = FieldType.Dropdown,
            DropdownItems = new List<string> { "Flight", "Hotel", "Cruise" } // Load from DB
        },
        new FormField 
        { 
            Label = "Supplier", 
            PropertyName = "SupplierId", 
            Type = FieldType.Dropdown,
            DropdownItems = new List<string> { "Air Canada", "Marriott", "Royal Caribbean" }
        }
    };
}
```

3. Update `EntityDetailForm.cs` to use it:

```csharp
case "product-suppliers":
    this.Text = "Travel Experts - Product-Suppliers";
    lblMasterTitle.Text = "All Product-Supplier Links";
    lblSectionTitle.Text = "Link Information";
    formBuilder.BuildForm(EntityFieldConfigurations.GetProductSupplierFields());
    break;
```

---

### Task 3: Load Data from Database into Form

When a user selects an item from the list:

```csharp
private void LoadPackageDetails(int packageId)
{
    // 1. Get data from database
    var package = PackageDB.GetPackageById(packageId);
    
    // 2. Create dictionary with PropertyName → Value
    var values = new Dictionary<string, object>
    {
        { "PkgName", package.PkgName },
        { "PkgStartDate", package.PkgStartDate },
        { "PkgEndDate", package.PkgEndDate },
        { "PkgBasePrice", package.PkgBasePrice.ToString("C") },
        { "PkgAgencyCommission", package.PkgAgencyCommission.ToString("C") },
        { "PkgDesc", package.PkgDesc }
    };
    
    // 3. Set all values at once
    formBuilder.SetAllValues(values);
}
```

**Pro Tip:** The dictionary keys MUST match the `PropertyName` from your field config!

---

### Task 4: Save Data from Form to Database

When user clicks Save button:

```csharp
private void btnSave_Click(object sender, EventArgs e)
{
    // 1. Get all values from form
    var values = formBuilder.GetAllValues();
    
    // 2. Create/update your entity object
    var package = new Package
    {
        PackageId = currentPackageId,
        PkgName = values["PkgName"].ToString(),
        PkgStartDate = (DateTime)values["PkgStartDate"],
        PkgEndDate = (DateTime)values["PkgEndDate"],
        PkgBasePrice = decimal.Parse(values["PkgBasePrice"].ToString().Replace("$", "").Replace(",", "")),
        PkgAgencyCommission = decimal.Parse(values["PkgAgencyCommission"].ToString().Replace("$", "").Replace(",", "")),
        PkgDesc = values["PkgDesc"].ToString()
    };
    
    // 3. Save to database
    PackageDB.UpdatePackage(package);
    
    MessageBox.Show("Saved successfully!");
}
```

---

### Task 5: Add Validation

You can add validation before saving:

```csharp
private bool ValidateForm()
{
    var values = formBuilder.GetAllValues();
    
    // Check required fields
    if (string.IsNullOrWhiteSpace(values["PkgName"]?.ToString()))
    {
        MessageBox.Show("Package Name is required!", "Validation Error");
        return false;
    }
    
    // Check date logic
    DateTime startDate = (DateTime)values["PkgStartDate"];
    DateTime endDate = (DateTime)values["PkgEndDate"];
    
    if (endDate <= startDate)
    {
        MessageBox.Show("End Date must be after Start Date!", "Validation Error");
        return false;
    }
    
    // Check price
    decimal price = decimal.Parse(values["PkgBasePrice"].ToString().Replace("$", ""));
    if (price <= 0)
    {
        MessageBox.Show("Price must be greater than zero!", "Validation Error");
        return false;
    }
    
    return true;
}

private void btnSave_Click(object sender, EventArgs e)
{
    if (!ValidateForm()) return;
    
    // ... save logic
}
```

---

## 🎨 Field Layout

Fields are arranged in a **2-column grid** automatically:

```
┌─────────────────────┬─────────────────────┐
│ PACKAGE NAME        │ START DATE          │
│ [Caribbean New Year]│ [2025-01-01     ▼]  │
├─────────────────────┼─────────────────────┤
│ END DATE            │ BASE PRICE          │
│ [2025-01-15     ▼]  │ [$2,499.00         ]│
├─────────────────────┴─────────────────────┤
│ DESCRIPTION                                │
│ [Experience the ultimate Caribbean    ↕]   │
│ [getaway! Ring in the new year...     ↕]   │
└────────────────────────────────────────────┘
```

**Multiline fields** automatically span both columns.

---

## 🚨 Common Mistakes

### ❌ Mistake 1: PropertyName Doesn't Match Database

```csharp
// WRONG:
new FormField { Label = "Name", PropertyName = "PackageName", ... }

// RIGHT (matches database column):
new FormField { Label = "Name", PropertyName = "PkgName", ... }
```

### ❌ Mistake 2: Forgetting to Convert Types

```csharp
// WRONG:
package.PkgBasePrice = values["PkgBasePrice"];  // Object, not decimal!

// RIGHT:
package.PkgBasePrice = decimal.Parse(values["PkgBasePrice"].ToString().Replace("$", ""));
```

### ❌ Mistake 3: Not Handling Null Values

```csharp
// WRONG:
package.PkgDesc = values["PkgDesc"].ToString();  // Crashes if null!

// RIGHT:
package.PkgDesc = values["PkgDesc"]?.ToString() ?? "";
```

### ❌ Mistake 4: Using Wrong FieldType

```csharp
// WRONG - Money should be Decimal:
new FormField { Label = "Price", PropertyName = "PkgBasePrice", Type = FieldType.Number }

// RIGHT:
new FormField { Label = "Price", PropertyName = "PkgBasePrice", Type = FieldType.Decimal }
```

---

## 📊 Database Column Reference

Quick reference for field PropertyNames:

### Packages
```
PkgName, PkgStartDate, PkgEndDate, PkgDesc, PkgBasePrice, PkgAgencyCommission
```

### Agents
```
AgtFirstName, AgtMiddleInitial, AgtLastName, AgtBusPhone, AgtEmail, AgtPosition, AgencyId
```

### Agencies
```
AgncyAddress, AgncyCity, AgncyProv, AgncyPostal, AgncyCountry, AgncyPhone, AgncyFax
```

### Products
```
ProdName
```

### Suppliers
```
SupName
```

---

## 🔧 Troubleshooting

### Problem: Field not showing up

**Check:**
1. Did you add it to the correct `Get[Entity]Fields()` method?
2. Did you rebuild the project?
3. Is the `PropertyName` spelled correctly?

### Problem: Can't save values

**Check:**
1. Does the `PropertyName` match the database column exactly?
2. Are you converting the value to the right type?
3. Did you handle null values?

### Problem: Form looks weird

**Check:**
1. Is `pnlFieldGrid` the container you're passing to `DynamicFormBuilder`?
2. Did you set the container's size correctly?
3. Are you clearing the form before rebuilding?

---

## 💡 Pro Tips

### Tip 1: Format Money Display

```csharp
values["PkgBasePrice"] = package.PkgBasePrice.ToString("C");  // $2,499.00
```

### Tip 2: Format Dates Display

```csharp
values["PkgStartDate"] = package.PkgStartDate;  // DateTimePicker handles this
```

### Tip 3: Reuse Field Configs

If multiple entities share fields, create a helper:

```csharp
private static FormField AddressField()
{
    return new FormField { Label = "Address", PropertyName = "Address", Type = FieldType.Text };
}
```

### Tip 4: Load Dropdown Items Dynamically

```csharp
new FormField 
{ 
    Label = "Agency", 
    PropertyName = "AgencyId", 
    Type = FieldType.Dropdown,
    DropdownItems = AgencyDB.GetAllAgencies()
        .Select(a => $"{a.AgencyId}|{a.AgncyAddress}")
        .ToList()
}
```

---

## 📞 Need Help?

**Questions to ask:**
1. What entity am I working with? (Packages, Agents, etc.)
2. What's the database column name? (Check the database schema)
3. What type of input do I need? (Text, Date, Dropdown, etc.)
4. Is it required or optional?
5. Any validation rules?

**Then:** Add the field config to `Util.cs` in the appropriate method!

---

## ✅ Quick Checklist

When adding a new field:

- [ ] Added to correct `Get[Entity]Fields()` method in `Util.cs`
- [ ] `PropertyName` matches database column exactly
- [ ] Chose correct `FieldType`
- [ ] Set `MaxLength` if applicable
- [ ] Added load logic in `Load[Entity]Details()`
- [ ] Added save logic in `btnSave_Click()`
- [ ] Added validation if required
- [ ] Tested with sample data
- [ ] Tested with real database

---

## 🎓 Summary

**What you need to know:**
1. One form handles all entities (Packages, Agents, Agencies, etc.)
2. Fields are defined in `Util.cs` → `EntityFieldConfigurations`
3. `DynamicFormBuilder` creates the UI automatically
4. `PropertyName` must match database columns
5. Use `GetAllValues()` and `SetAllValues()` for data binding

**What you DON'T need to do:**
- ❌ Create separate forms for each entity
- ❌ Drag and drop controls in the designer
- ❌ Manually position labels and textboxes
- ❌ Write repetitive UI code

The system handles all of that for you! 🎉

---

*Last Updated: November 23, 2025*
*Questions? Ask Rob or check the code comments in Util.cs*