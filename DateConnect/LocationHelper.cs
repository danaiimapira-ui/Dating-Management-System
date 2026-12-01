using System;
using System.Drawing;
using System.Windows.Forms;
using System.Threading.Tasks;
using System.Linq;
using DateConnect.Data;
using DateConnect.DataStructures;
using DateConnect.Matching;
using DateConnect.Models;

namespace DateConnect
{
    // Helper methods for working with locations and the location search box.
    public static class LocationHelpers
    {
        public static DynamicArray<DateConnect.Matching.PlaceResult> LoadStoredPlaces()
        {
            DynamicArray<DateConnect.Matching.PlaceResult> places = new DynamicArray<DateConnect.Matching.PlaceResult>();

            try
            {
                using (DateConnectDbContext databaseContext = new DateConnectDbContext())
                {
                    var storedLocations = databaseContext.Locations
                        .OrderBy(location => location.Name)
                        .ToList();

                    foreach (Location location in storedLocations)
                    {
                        DateConnect.Matching.PlaceResult storedPlace = new DateConnect.Matching.PlaceResult
                        {
                            Name = location.Name,
                            Region = location.District,
                            Latitude = Convert.ToDouble(location.Latitude),
                            Longitude = Convert.ToDouble(location.Longitude)
                        };

                        places.Add(storedPlace);
                    }
                }
            }
            catch (Exception)
            {
            }

            return places;
        }

        // Gets the ID of a place in the database, creating it if it doesn't exist.
        public static int GetOrCreateLocationId(DateConnectDbContext databaseContext, DateConnect.Matching.PlaceResult place)
        {
            if (place == null)
                throw new ArgumentNullException(nameof(place));

            string name = place.Name.Trim();

            if (name.Length == 0 || name.Length > 100)
                throw new ArgumentException("Invalid place name.");

            string district = place.Region.Trim();

            if (district.Length == 0)
                district = "Unknown";

            if (district.Length > 50)
                district = district.Substring(0, 50);

            Location? existingLocation = databaseContext.Locations
                .FirstOrDefault(location => location.Name == name);

            if (existingLocation != null)
                return existingLocation.LocationID;

            Location newLocation = new Location
            {
                Name = name,
                District = district,
                Latitude = Convert.ToDecimal(place.Latitude),
                Longitude = Convert.ToDecimal(place.Longitude)
            };

            databaseContext.Locations.Add(newLocation);
            databaseContext.SaveChanges();

            return newLocation.LocationID;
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
        public static DateConnect.Matching.PlaceResult? GetSelected(ComboBox combo)
        {
            return combo.SelectedItem as DateConnect.Matching.PlaceResult;
        }

        // Sets the selected PlaceResult in a ComboBox, clearing the selection if the provided place is null.
        public static void SetSaved(ComboBox combo, DateConnect.Matching.PlaceResult place)
        {
            combo.Items.Clear();
            combo.Items.Add(place);
            combo.SelectedIndex = 0;
        }
    }
}