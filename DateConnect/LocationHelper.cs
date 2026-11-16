using System;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;
using DateConnect.Database;

namespace DateConnect
{
    /// <summary>One entry of the location drop-down: the database id plus the text shown to the user.</summary>
    public class LocationItem
    {
        public int LocationID { get; }
        public string Name { get; }

        public LocationItem(int locationID, string name)
        {
            LocationID = locationID;
            Name = name;
        }

        // The ComboBox shows whatever ToString() returns.
        public override string ToString()
        {
            return Name;
        }
    }

    /// <summary>Shared helpers so RegisterForm and ProfileForm fill and read the location drop-down the same way.</summary>
    public static class LocationHelper
    {
        /// <summary>Fills the drop-down with every row of the Locations table, A to Z. Users can only pick from the list.</summary>
        public static void FillComboBox(ComboBox combo)
        {
            combo.DropDownStyle = ComboBoxStyle.DropDownList;
            combo.Items.Clear();

            try
            {
                DatabaseManager db = new DatabaseManager();

                using (SqlConnection connection = db.GetConnection())
                {
                    connection.Open();

                    string query = "SELECT LocationID, Name FROM Locations ORDER BY Name";

                    using (SqlCommand command = new SqlCommand(query, connection))
                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            combo.Items.Add(new LocationItem(reader.GetInt32(0), reader.GetString(1)));
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Unable to load the locations: " + ex.Message,
                    "Locations Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }

        /// <summary>The LocationID of the chosen item, or null when nothing is chosen.</summary>
        public static int? GetSelectedId(ComboBox combo)
        {
            LocationItem? item = combo.SelectedItem as LocationItem;
            if (item == null) return null;
            return item.LocationID;
        }

        public static void SelectById(ComboBox combo, int locationId)
        {
            combo.SelectedIndex = -1;
            for (int i = 0; i < combo.Items.Count; i++)
            {
                LocationItem? item = combo.Items[i] as LocationItem;
                if (item != null && item.LocationID == locationId)
                {
                    combo.SelectedIndex = i;
                    return;
                }
            }
        }

        /// <summary>Used for old profiles that only have typed text: selects the item with the same name, if any.</summary>
        public static void SelectByName(ComboBox combo, string name)
        {
            combo.SelectedIndex = -1;
            if (string.IsNullOrWhiteSpace(name)) return;
            string wanted = name.Trim();
            for (int i = 0; i < combo.Items.Count; i++)
            {
                LocationItem? item = combo.Items[i] as LocationItem;
                if (item != null && string.Equals(item.Name, wanted, StringComparison.OrdinalIgnoreCase))
                {
                    combo.SelectedIndex = i;
                    return;
                }
            }
        }
    }
}