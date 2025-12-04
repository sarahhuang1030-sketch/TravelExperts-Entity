using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace Workshop03.Utils;

// Field configuration class
public class FormField
{
    public string Label { get; set; }
    public string PropertyName { get; set; }
    public FieldType Type { get; set; }
    public bool ReadOnly { get; set; }
    public int? MaxLength { get; set; }
    public List<string> DropdownItems { get; set; } // For dropdown fields
}

public enum FieldType
{
    Text,
    Number,
    Date,
    Decimal,
    Multiline,
    Dropdown,
    Email,
    Phone,
    ProductList  // New type for managing products in packages
}

// Dynamic form builder
public class DynamicFormBuilder(Panel container)
{
    private Panel fieldContainer = container;
    private Dictionary<string, Control> fieldControls = new Dictionary<string, Control>();
    private int currentY = 0;
    private const int LABEL_HEIGHT = 20;
    private const int FIELD_HEIGHT = 25;
    private const int MULTILINE_HEIGHT = 80;
    private const int SPACING = 20;
    private const int COLUMN_WIDTH = 400;
    private const int COLUMN_GAP = 25;

    // Build form fields in a 2-column grid
    public void BuildForm(List<FormField> fields)
    {
        ClearForm();
        currentY = 0;

        // Arrange fields in 2 columns
        for (int i = 0; i < fields.Count; i += 2)
        {
            // Left column
            CreateField(fields[i], 0);

            // Right column (if exists)
            if (i + 1 < fields.Count)
            {
                CreateField(fields[i + 1], COLUMN_WIDTH + COLUMN_GAP);
            }
            else
            {
                // If odd number of fields, move to next row
                currentY += GetFieldHeight(fields[i]) + SPACING;
            }
        }
    }

    private void CreateField(FormField field, int xPosition)
    {
        // Create label
        Label label = new()
        {
            Text = field.Label.ToUpper(),
            Location = new Point(xPosition, currentY),
            AutoSize = false,
            Size = new Size(COLUMN_WIDTH, LABEL_HEIGHT),
            Font = new Font("Segoe UI", 9F, FontStyle.Bold),
            ForeColor = Color.FromArgb(100, 116, 139)
        };
        fieldContainer.Controls.Add(label);

        // Create input control based on type
        Control inputControl = CreateInputControl(field, xPosition);
        fieldControls[field.PropertyName] = inputControl;
        fieldContainer.Controls.Add(inputControl);

        // Move to next row only after processing right column
        if (xPosition == 0)
        {
            // Don't increment Y yet, wait for right column
        }
        else
        {
            currentY += GetFieldHeight(field) + SPACING;
        }
    }

    private Control CreateInputControl(FormField field, int xPosition)
    {
        int yPosition = currentY + LABEL_HEIGHT + 5;

        switch (field.Type)
        {
            case FieldType.ProductList:
                // Create a panel to hold product management UI
                var productPanel = new Panel
                {
                    Location = new Point(xPosition, yPosition),
                    Size = new Size(COLUMN_WIDTH * 2 + COLUMN_GAP, 300),
                    BorderStyle = BorderStyle.FixedSingle,
                    BackColor = Color.FromArgb(248, 250, 252),
                    AutoScroll = true
                };

                // Add dropdown for available products
                var lblAvailable = new Label
                {
                    Text = "Select Product to Add:",
                    Location = new Point(10, 10),
                    Size = new Size(200, 20),
                    Font = new Font("Segoe UI", 9F, FontStyle.Bold),
                    ForeColor = Color.FromArgb(100, 116, 139)
                };
                productPanel.Controls.Add(lblAvailable);

                var cmbProducts = new ComboBox
                {
                    Location = new Point(10, 35),
                    Size = new Size(600, 25),
                    Font = new Font("Segoe UI", 9F),
                    DropDownStyle = ComboBoxStyle.DropDownList,
                    Name = "cmbAvailableProducts"
                };
                productPanel.Controls.Add(cmbProducts);

                var btnAdd = new Button
                {
                    Location = new Point(620, 35),
                    Size = new Size(100, 25),
                    Text = "Add →",
                    Font = new Font("Segoe UI", 9F, FontStyle.Bold),
                    BackColor = Color.FromArgb(5, 150, 105),
                    ForeColor = Color.White,
                    FlatStyle = FlatStyle.Flat,
                    Name = "btnAddProduct"
                };
                btnAdd.FlatAppearance.BorderSize = 0;
                productPanel.Controls.Add(btnAdd);

                // Add list for current products
                var lblCurrent = new Label
                {
                    Text = "Products in Package:",
                    Location = new Point(10, 75),
                    Size = new Size(200, 20),
                    Font = new Font("Segoe UI", 9F, FontStyle.Bold),
                    ForeColor = Color.FromArgb(100, 116, 139)
                };
                productPanel.Controls.Add(lblCurrent);

                var lstProducts = new ListBox
                {
                    Location = new Point(10, 100),
                    Size = new Size(600, 180),
                    Font = new Font("Segoe UI", 9F),
                    Name = "lstPackageProducts"
                };
                productPanel.Controls.Add(lstProducts);

                var btnRemove = new Button
                {
                    Location = new Point(620, 100),
                    Size = new Size(100, 25),
                    Text = "Remove",
                    Font = new Font("Segoe UI", 9F, FontStyle.Bold),
                    BackColor = Color.FromArgb(220, 38, 38),
                    ForeColor = Color.White,
                    FlatStyle = FlatStyle.Flat,
                    Name = "btnRemoveProduct"
                };
                btnRemove.FlatAppearance.BorderSize = 0;
                productPanel.Controls.Add(btnRemove);

                return productPanel;

            case FieldType.Multiline:
                return new TextBox
                {
                    Location = new Point(xPosition, yPosition),
                    Size = new Size(COLUMN_WIDTH, MULTILINE_HEIGHT),
                    Font = new Font("Segoe UI", 10F),
                    ForeColor = Color.FromArgb(30, 41, 59),
                    BorderStyle = BorderStyle.FixedSingle,
                    Multiline = true,
                    ScrollBars = ScrollBars.Vertical,
                    ReadOnly = field.ReadOnly,
                    MaxLength = field.MaxLength ?? 1000
                };

            case FieldType.Dropdown:
                ComboBox combo = new()
                {
                    Location = new Point(xPosition, yPosition),
                    Size = new Size(COLUMN_WIDTH, FIELD_HEIGHT),
                    Font = new Font("Segoe UI", 10F),
                    ForeColor = Color.FromArgb(30, 41, 59),
                    BackColor = Color.White,
                    DropDownStyle = ComboBoxStyle.DropDownList,
                    FlatStyle = FlatStyle.Standard,
                    Enabled = !field.ReadOnly
                };
                if (field.DropdownItems != null)
                {
                    combo.Items.AddRange(field.DropdownItems.ToArray());
                }
                return combo;

            case FieldType.Date:
                return new DateTimePicker
                {
                    Location = new Point(xPosition, yPosition),
                    Size = new Size(COLUMN_WIDTH, FIELD_HEIGHT),
                    Font = new Font("Segoe UI", 10F),
                    Format = DateTimePickerFormat.Short,
                    Enabled = !field.ReadOnly
                };

            case FieldType.Number:
            case FieldType.Decimal:
                return new TextBox
                {
                    Location = new Point(xPosition, yPosition),
                    Size = new Size(COLUMN_WIDTH, FIELD_HEIGHT),
                    Font = new Font("Segoe UI", 10F),
                    ForeColor = Color.FromArgb(30, 41, 59),
                    BorderStyle = BorderStyle.FixedSingle,
                    ReadOnly = field.ReadOnly,
                    MaxLength = field.MaxLength ?? 50
                };

            case FieldType.Text:
            case FieldType.Email:
            case FieldType.Phone:
            default:
                return new TextBox
                {
                    Location = new Point(xPosition, yPosition),
                    Size = new Size(COLUMN_WIDTH, FIELD_HEIGHT),
                    Font = new Font("Segoe UI", 10F),
                    ForeColor = Color.FromArgb(30, 41, 59),
                    BorderStyle = BorderStyle.FixedSingle,
                    ReadOnly = field.ReadOnly,
                    MaxLength = field.MaxLength ?? 100
                };
        }
    }

    private int GetFieldHeight(FormField field)
    {
        return field.Type == FieldType.Multiline 
            ? LABEL_HEIGHT + 5 + MULTILINE_HEIGHT 
            : field.Type == FieldType.ProductList
            ? LABEL_HEIGHT + 5 + 300
            : LABEL_HEIGHT + 5 + FIELD_HEIGHT;
    }

    // Get value from a field
    public object GetFieldValue(string propertyName)
    {
        if (!fieldControls.TryGetValue(propertyName, out Control? control))
            return null;
        if (control is TextBox textBox)
            return textBox.Text;
        else if (control is ComboBox comboBox)
            return comboBox.SelectedItem?.ToString();
        else if (control is DateTimePicker datePicker)
            return datePicker.Value;

        return null;
    }

    // Set value to a field
    public void SetFieldValue(string propertyName, object value)
    {
        if (!fieldControls.TryGetValue(propertyName, out Control? control))
            return;

        if (control is TextBox textBox)
        {
            // Allow null/empty for text fields
            textBox.Text = value?.ToString() ?? string.Empty;
        }
        else if (control is ComboBox comboBox)
        {
            comboBox.SelectedItem = value?.ToString();
        }
        else if (control is DateTimePicker datePicker)
        {
            if (value is DateTime dateValue)
            {
                datePicker.Value = dateValue;
            }
            else if (value != null && value.GetType() == typeof(DateTime?))
            {
                var nullableDate = (DateTime?)value;
                if (nullableDate.HasValue)
                {
                    datePicker.Value = nullableDate.Value;
                }
            }
        }
    }

    // Get all field values as dictionary
    public Dictionary<string, object> GetAllValues()
    {
        var values = new Dictionary<string, object>();
        foreach (var kvp in fieldControls)
        {
            values[kvp.Key] = GetFieldValue(kvp.Key);
        }
        return values;
    }

    // Set all field values from dictionary
    public void SetAllValues(Dictionary<string, object> values)
    {
        foreach (var kvp in values)
        {
            SetFieldValue(kvp.Key, kvp.Value);
        }
    }

    // Clear the form
    public void ClearForm()
    {
        fieldContainer.Controls.Clear();
        fieldControls.Clear();
        currentY = 0;
    }

    // Enable/disable all fields
    public void SetFieldsEnabled(bool enabled)
    {
        foreach (var control in fieldControls.Values)
        {
            control.Enabled = enabled;
        }
    }

    // Get a specific control by property name
    public Control GetControl(string propertyName)
    {
        return fieldControls.TryGetValue(propertyName, out Control control) ? control : null;
    }

    // Find a control within a container by name
    public Control FindControlByName(Control container, string name)
    {
        if (container.Name == name) return container;
        
        foreach (Control child in container.Controls)
        {
            var found = FindControlByName(child, name);
            if (found != null) return found;
        }
        
        return null;
    }
}

// Example: Entity-specific field configurations
public static class EntityFieldConfigurations
{
    // Package fields
    public static List<FormField> GetPackageFields()
    {
        return
        [
           new FormField
            {
                Label = "Package Name",
                PropertyName = "PkgName",
                Type = FieldType.Text,
                MaxLength = 50
            },
            new FormField
            {
                Label = "Start Date",
                PropertyName = "PkgStartDate",
                Type = FieldType.Date
            },
            new FormField
            {
                Label = "End Date",
                PropertyName = "PkgEndDate",
                Type = FieldType.Date
            },
            new FormField
            {
                Label = "Base Price",
                PropertyName = "PkgBasePrice",
                Type = FieldType.Decimal
            },
            new FormField
            {
                Label = "Agency Commission",
                PropertyName = "PkgAgencyCommission",
                Type = FieldType.Decimal
            },
            new FormField
            {
                Label = "Description",
                PropertyName = "PkgDesc",
                Type = FieldType.Multiline,
                MaxLength = 500
            },
            new FormField
            {
                Label = "Package Products",
                PropertyName = "PackageProducts",
                Type = FieldType.ProductList
            }
        ];
    }

    // Agent fields
    public static List<FormField> GetAgentFields()
    {
        return
        [
            new FormField { Label = "First Name", PropertyName = "AgtFirstName", Type = FieldType.Text, MaxLength = 20 },
            new FormField { Label = "Middle Initial", PropertyName = "AgtMiddleInitial", Type = FieldType.Text, MaxLength = 1 },
            new FormField { Label = "Last Name", PropertyName = "AgtLastName", Type = FieldType.Text, MaxLength = 20 },
            new FormField { Label = "Business Phone", PropertyName = "AgtBusPhone", Type = FieldType.Phone, MaxLength = 20 },
            new FormField { Label = "Email", PropertyName = "AgtEmail", Type = FieldType.Email, MaxLength = 50 },
            new FormField 
            { 
                Label = "Position", 
                PropertyName = "AgtPosition", 
                Type = FieldType.Dropdown, 
                MaxLength = 20,
                DropdownItems =
                [
                    "Junior Agent", 
                    "Intermediate Agent", 
                    "Senior Agent" 
                ]
            },
            new FormField
            {
                Label = "Agency",
                PropertyName = "AgencyId",
                Type = FieldType.Dropdown
            }
        ];
    }

    // Agency fields
    public static List<FormField> GetAgencyFields()
    {
        return
        [
            new FormField { Label = "Address", PropertyName = "AgncyAddress", Type = FieldType.Text, MaxLength = 50 },
            new FormField { Label = "City", PropertyName = "AgncyCity", Type = FieldType.Text, MaxLength = 50 },
            new FormField { Label = "Province", PropertyName = "AgncyProv", Type = FieldType.Text, MaxLength = 2 },
            new FormField { Label = "Postal Code", PropertyName = "AgncyPostal", Type = FieldType.Text, MaxLength = 7 },
            new FormField { Label = "Country", PropertyName = "AgncyCountry", Type = FieldType.Text, MaxLength = 50 },
            new FormField { Label = "Phone", PropertyName = "AgncyPhone", Type = FieldType.Phone, MaxLength = 20 },
            new FormField { Label = "Fax", PropertyName = "AgncyFax", Type = FieldType.Phone, MaxLength = 20 }
        ];
    }

    // Product fields
    public static List<FormField> GetProductFields()
    {
        return
        [
            new FormField { Label = "Product Name", PropertyName = "ProdName", Type = FieldType.Text, MaxLength = 50 }
        ];
    }

    // Supplier fields
    public static List<FormField> GetSupplierFields()
    {
        return
        [
            new FormField { Label = "Supplier Name", PropertyName = "SupName", Type = FieldType.Text, MaxLength = 50 }
        ];
    }

    public static List<FormField> GetProductSupplierFields()
    {
        return
        [
            new FormField { Label = "Product", PropertyName = "ProductId", Type = FieldType.Dropdown },
            new FormField { Label = "Supplier", PropertyName = "SupplierId", Type = FieldType.Dropdown }
        ];
    }
}