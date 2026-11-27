using System;
using System.Drawing;
using System.Windows.Forms;
using System.Threading.Tasks;
using Microsoft.Data.SqlClient;
using DateConnect.Database;
using DateConnect.DataStructures;
using DateConnect.Matching;


namespace DateConnect
{
    // Helper methods for working with locations and the location search box.
    public static class LocationHelpers
    {
        public static DynamicArray<PlaceResult> LoadStoredPlaces()
        {
            DynamicArray<PlaceResult> places = new DynamicArray<PlaceResult>();
            try
            {
                DatabaseManager databaseManager = new DatabaseManager(); 
                using (SqlConnection connection = databaseManager.GetConnection())
                {
                    connection.Open();
                    string query = "SELECT Name, District, Latitude, Longitude FROM Locations ORDER BY Name";
                    using (SqlCommand command = new SqlCommand(query, connection))
                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            PlaceResult storedPlace = new PlaceResult();
                            storedPlace.Name = reader.GetString(0);
                            storedPlace.Region = reader.GetString(1);
                            storedPlace.Latitude = Convert.ToDouble(reader.GetDecimal(2));
                            storedPlace.Longitude = Convert.ToDouble(reader.GetDecimal(3));
                            places.Add(storedPlace);
                        }
                    }
                }
            }
            catch (Exception)
            {
            }
            return places;
        }

        // Gets the ID of a place in the database, creating it if it doesn't exist.
        public static int GetOrCreateLocationId(SqlConnection connection, PlaceResult place, SqlTransaction transaction = null)
        {
            if (place == null) throw new ArgumentNullException("place");
            string name = place.Name.Trim();
            if (name.Length == 0 || name.Length > 100) throw new ArgumentException("Invalid place name.");
            string district = place.Region.Trim();
            if (district.Length == 0) district = "Unknown";
            if (district.Length > 50) district = district.Substring(0, 50);

            const string findOrInsertQuery =  
                "DECLARE @id INT; " +
                "SELECT @id = LocationID FROM Locations WHERE Name = @Name; " +
                "IF @id IS NULL " +
                "BEGIN " +
                "  INSERT INTO Locations (Name, District, Latitude, Longitude) VALUES (@Name, @District, @Latitude, @Longitude); " +
                "  SET @id = SCOPE_IDENTITY(); " +
                "END " +
                "SELECT @id;";

            using (SqlCommand command = new SqlCommand(findOrInsertQuery, connection, transaction))
            {
                command.Parameters.AddWithValue("@Name", name);
                command.Parameters.AddWithValue("@District", district);
                command.Parameters.AddWithValue("@Latitude", (decimal)place.Latitude);
                command.Parameters.AddWithValue("@Longitude", (decimal)place.Longitude);
                return Convert.ToInt32(command.ExecuteScalar());
            }
        }

        // Creates a new LocationService instance with the stored places loaded from the database.
        public static LocationService CreateService()
        {
            return new LocationService(LoadStoredPlaces());
        }

        // Attaches a location search service to a ComboBox, enabling dynamic search and selection of places.
        public static void Attach(ComboBox combo, LocationService service)
        {
            combo.DropDownStyle = ComboBoxStyle.DropDown;  
            combo.Items.Clear();

            ToolTip hintToolTip = new ToolTip();            

            System.Windows.Forms.Timer typingTimer = new System.Windows.Forms.Timer();
            typingTimer.Interval = 600;  
            bool isUpdating = false;      
            int latestSearchId = 0;    

            async Task RunSearchAsync()
            {
                string typedText = combo.Text; 
                if (typedText.Trim().Length == 0) return;

                int currentSearchId = ++latestSearchId; 

                LocationSearchResult searchResult;  
                try
                {
                    searchResult = await service.SearchAsync(typedText);
                }
                catch (Exception)
                {
                    return;
                }

                if (currentSearchId != latestSearchId || combo.IsDisposed) return;

                if (searchResult.Places.Count == 0)
                {
                    if (combo.ContainsFocus && searchResult.Message.Length > 0)
                        hintToolTip.Show(searchResult.Message, combo, 0, combo.Height + 2, 4000);
                    return;
                }

                hintToolTip.Hide(combo);

                isUpdating = true;
                try
                {
                    int caretPosition = combo.SelectionStart;  

                    combo.BeginUpdate();
                    combo.Items.Clear();
                    for (int placeIndex = 0; placeIndex < searchResult.Places.Count; placeIndex++)  
                        combo.Items.Add(searchResult.Places[placeIndex]);
                    combo.EndUpdate();

                    combo.Text = typedText;   
                    combo.SelectionStart = Math.Min(caretPosition, combo.Text.Length);
                    combo.SelectionLength = 0;
                }
                finally
                {
                    isUpdating = false;
                }

                if (combo.ContainsFocus)
                {
                    combo.DroppedDown = true;
                    Cursor.Current = Cursors.Default;
                }
            }

            combo.TextChanged += (sender, eventArguments) =>  
            {
                if (isUpdating) return;
                if (!combo.ContainsFocus) return;

               
                if (combo.SelectedItem != null && combo.Text == combo.SelectedItem.ToString()) return;

                typingTimer.Stop();
                if (combo.Text.Trim().Length >= 3)   
                    typingTimer.Start();
            };

            typingTimer.Tick += async (sender, eventArguments) =>  
            {
                typingTimer.Stop();
                await RunSearchAsync();
            };

            combo.Leave += (sender, eventArguments) =>  
            {
                typingTimer.Stop();
                hintToolTip.Hide(combo);
                if (combo.SelectedItem == null && combo.Items.Count == 1)
                    combo.SelectedIndex = 0;
            };

            combo.Disposed += (sender, eventArguments) => 
            {
                typingTimer.Stop();
                typingTimer.Dispose();
                hintToolTip.Dispose();
            };
        }

        // Gets the selected PlaceResult from a ComboBox, returning null if none is selected or if the selected item is not a PlaceResult.
        public static PlaceResult GetSelected(ComboBox combo)
        {
            return combo.SelectedItem as PlaceResult;
        }

        // Sets the selected PlaceResult in a ComboBox, clearing the selection if the provided place is null.
        public static void SetSaved(ComboBox combo, PlaceResult place)
        {
            combo.Items.Clear();
            combo.Items.Add(place);
            combo.SelectedIndex = 0;
        }
    }
}