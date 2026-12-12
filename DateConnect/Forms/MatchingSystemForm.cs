using DateConnect.Data;
using DateConnect.DataStructures;
using DateConnect.MachineLearning;
using DateConnect.Matching;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DateConnect
{
    public partial class MatchingSystemForm : Form
    {
        private readonly List<Image> photos = new List<Image>();
        private int photoIndex;
        private int photoRequestId;
        private MatchEngine engine;
        private ScoredMatch current;
        private MatchProfile viewer;
        private DynamicArray<MatchProfile> candidates;
        private readonly MatchRepository repo;
        private readonly int dbUserId;
        private readonly MatchRequestManager requestManager = new MatchRequestManager();
        private readonly MatchPredictionModel mlModel = new MatchPredictionModel();
        private string mlModelStatus = "Not checked";
        private bool incomingRequestMode;
        private int incomingRequestId;
        private int incomingSenderUserId;
        private MatchProfile incomingProfile;
        private Image defaultPlaceholder;
        private static readonly Color Burgundy = Color.FromArgb(139, 30, 63);
        private static readonly Color SoftPink = Color.FromArgb(248, 222, 230);

        // Constructor for the matching system form, used for normal matching mode
        public MatchingSystemForm(int userId, MatchRepository repository)
        {
            if (repository == null)
                throw new ArgumentNullException("repository");

            InitializeComponent();

            labelLocationIcon.Text = "";
            labelLocationIcon.Image = Properties.Resources.location_pin;
            labelLocationIcon.ImageAlign = ContentAlignment.MiddleCenter;
            labelLocationIcon.BackColor = Color.Transparent;

            dbUserId = userId;
            repo = repository;
            SetButtonsEnabled(false);
            ShowPhoto(0);
            MakePhotoArrowCircular(buttonPrevPhoto);
            MakePhotoArrowCircular(buttonNextPhoto);
            ConfigureLocationIcon();

            Load += async (s, e) => await LoadMatchingDataAsync();
        }

        // Constructor for the matching system form, used for incoming request mode
        public MatchingSystemForm(
            int userId,
            int requestId,
            int senderUserId,
            MatchRepository repository)
        {
            if (repository == null)
                throw new ArgumentNullException("repository");

            InitializeComponent();

            labelLocationIcon.Text = "";
            labelLocationIcon.Image = Properties.Resources.location_pin;
            labelLocationIcon.ImageAlign = ContentAlignment.MiddleCenter;
            labelLocationIcon.BackColor = Color.Transparent;

            dbUserId = userId;
            incomingRequestId = requestId;
            incomingSenderUserId = senderUserId;
            incomingRequestMode = true;
            repo = repository;

            Text = "Incoming Like Request";
            labelHeaderTitle.Text = "Someone likes you";
            roundedPanelScore.Visible = false;

            buttonLike.Text = "Accept";
            buttonLike.IconText = "\uE73E";
            buttonPass.Text = "Decline";
            buttonPass.IconText = "";

            SetButtonsEnabled(false);
            ShowPhoto(0);

            Load += async (s, e) => await LoadIncomingRequestAsync();
        }

        // Load the matching data for the current user, including their profile, candidates, and ML model
        private async Task LoadMatchingDataAsync()
        {
            try
            {
                viewer = await repo.LoadProfileAsync(dbUserId);

                if (viewer == null)
                {
                    MessageBox.Show(
                        "Create your profile first, then try matching.");

                    ShowEmptyState(
                        "Create your profile first",
                        "Add your details in My Profile, then come back to start matching.");

                    return;
                }

                if (string.IsNullOrWhiteSpace(viewer.Bio) ||
                    string.IsNullOrWhiteSpace(Convert.ToString(viewer.Interests)) ||
                    viewer.PreferredGenders == null ||
                    viewer.PreferredGenders.Count == 0)
                {
                    ShowEmptyState(
                        "Complete your profile first",
                        "Add your bio, interests, and choose your preferred genders in My Profile before you start matching.");

                    return;
                }

                candidates = await repo.LoadAllProfilesAsync();

                mlModel.LoadModel(out string modelMessage);
                mlModelStatus = modelMessage;

                engine = new MatchEngine(viewer, candidates, new WeightedMatchingStrategy(), mlModel);

                DynamicArray<int> excludedUsers =
                    await repo.LoadExcludedUsersAsync(dbUserId);

                engine.LoadExcludedUsers(excludedUsers);

                DynamicArray<MatchAction> previousActions =
                    await repo.LoadActionsAsync(dbUserId);

                engine.LoadHistory(previousActions);

                ShowNext();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Could not load matches: " + ex.Message,
                    "Matching Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        // Load the incoming request data for the current user, including the sender's profile and photos
        private async Task LoadIncomingRequestAsync()
        {
            try
            {
                incomingProfile =
                    await repo.LoadProfileAsync(incomingSenderUserId);

                if (incomingProfile == null)
                {
                    MessageBox.Show(
                        "The sender's profile could not be found.",
                        "Incoming Request",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);

                    Close();
                    return;
                }

                ShowProfile(incomingProfile, null);

                await LoadPhotosForUserAsync(incomingSenderUserId);
                SetButtonsEnabled(true);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Could not load the incoming request: " + ex.Message,
                    "Incoming Request Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);

                Close();
            }
        }

        // Display the profile information of a match, including name, age, gender, location, bio, and interests
        private void ShowProfile(MatchProfile profile, double? compatibility)
        {
            panelEmpty.Visible = false;

            string gender = Convert.ToString(profile.Gender) ?? "";
            string location = Convert.ToString(profile.LocationName) ?? "";
            string bio = Convert.ToString(profile.Bio) ?? "";

            labelName.Text = profile.Name + ", " + profile.Age;
            labelGenderIcon.Text = GetGenderIcon(gender);
            labelGender.Text = gender == "" ? "Not given" : gender;
            labelLocation.Text = location == "" ? "Location not given" : location;
            labelBio.Text = bio.Trim() == "" ? "No bio yet." : bio;

            if (compatibility.HasValue)
            {
                roundedPanelScore.Visible = true;
                labelScore.Text = compatibility.Value.ToString("0") + "%";
            }
            else
            {
                roundedPanelScore.Visible = false;
            }

            ShowInterests(Convert.ToString(profile.Interests) ?? "");
        }

        // Get the appropriate gender icon based on the gender string, returning a female symbol for "f", a male symbol for "m", and a bullet point for any other value
        private static string GetGenderIcon(string gender)
        {
            string genderLower = gender.Trim().ToLower();

            if (genderLower.StartsWith("f"))
                return "\u2640";

            if (genderLower.StartsWith("m"))
                return "\u2642";

            return "\u2022";
        }

        // Display the interests of a match as rounded labels in a flow layout panel, or show a message if no interests are added yet
        private void ShowInterests(string interests)
        {
            List<Control> oldTags = flowLayoutPanelInterests.Controls.Cast<Control>().ToList();
            flowLayoutPanelInterests.Controls.Clear();

            foreach (Control oldTag in oldTags)
                oldTag.Dispose();

            foreach (string interest in interests.Split(','))
            {
                string trimmed = interest.Trim();

                if (trimmed == "")
                    continue;

                RoundedLabel tag = new RoundedLabel();
                tag.Text = trimmed;
                tag.AutoSize = true;
                tag.BackColor = SoftPink;
                tag.ForeColor = Burgundy;
                tag.Font = new Font("Segoe UI", 9.6F);
                tag.Padding = new Padding(12, 5, 12, 5);
                tag.Margin = new Padding(0, 0, 8, 8);
                flowLayoutPanelInterests.Controls.Add(tag);
            }

            if (flowLayoutPanelInterests.Controls.Count == 0)
            {
                Label noInterests = new Label();
                noInterests.Text = "No interests added yet.";
                noInterests.AutoSize = true;
                noInterests.ForeColor = Color.FromArgb(150, 110, 125);
                noInterests.Font = new Font("Segoe UI", 10F);
                flowLayoutPanelInterests.Controls.Add(noInterests);
            }
        }

        // Show an empty state message with a title and text, and disable the like and pass buttons
        private void ShowEmptyState(string title, string text)
        {
            labelEmptyTitle.Text = title;
            labelEmptyText.Text = text;
            panelEmpty.Visible = true;
            panelEmpty.BringToFront();
            SetButtonsEnabled(false);
        }

        // Enable or disable the like and pass buttons based on the provided boolean value
        private void SetButtonsEnabled(bool enabled)
        {
            buttonLike.Enabled = enabled;
            buttonPass.Enabled = enabled;
        }

        // Perform the action of liking or passing on the current match, sending a request if liked, and saving the action to the database
        private async Task ActAsync(bool liked)
        {
            if (current == null) return;

            int targetUserID = current.Profile.UserId;

            SetButtonsEnabled(false);

            try
            {
                if (liked)
                {
                    bool requestSent = requestManager.SendRequest(
                        dbUserId,
                        targetUserID,
                        out string requestMessage);

                    if (!requestSent)
                    {
                        MessageBox.Show(
                            requestMessage,
                            "Match Request",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Warning);

                        SetButtonsEnabled(true);
                        return;
                    }
                }

                await repo.SaveActionAsync(
                    dbUserId,
                    targetUserID,
                    liked);

                if (liked)
                    engine.Like(current);
                else
                    engine.Pass(current);

                ShowNext();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Could not complete your action: " + ex.Message,
                    "Matching Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);

                SetButtonsEnabled(true);
            }
        }

        // Handle the action of accepting or rejecting an incoming request, updating the database and showing a message based on the result
        private async Task ActOnIncomingRequestAsync(bool accepted)
        {
            SetButtonsEnabled(false);

            try
            {
                bool successful;
                string message;

                if (accepted)
                {
                    successful = requestManager.AcceptRequest(
                        incomingRequestId,
                        dbUserId,
                        out message);
                }
                else
                {
                    successful = requestManager.RejectRequest(
                        incomingRequestId,
                        dbUserId,
                        out message);
                }

                if (!successful)
                {
                    MessageBox.Show(
                        message,
                        "Match Request",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);

                    SetButtonsEnabled(true);
                    return;
                }

                await repo.SaveActionAsync(
                    dbUserId,
                    incomingSenderUserId,
                    accepted);

                MessageBox.Show(
                    message,
                    accepted ? "Match Confirmed" : "Request Declined",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Could not process the incoming request: " + ex.Message,
                    "Match Request Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);

                SetButtonsEnabled(true);
            }
        }

        // Show the next match suggestion from the engine, or display an empty state if there are no more suggestions
        private void ShowNext()
        {
            current = engine.NextSuggestion();

            if (current == null)
            {
                ShowEmptyState("You've seen everyone for now",
                    "Check back later for new people, or see who you've already matched with.");
            }
            else
            {
                ShowProfile(current.Profile, current.FinalScore);
                SetButtonsEnabled(true);
            }

            _ = LoadPhotosForCurrentAsync();
        }

        // Dispose of the default placeholder image when the form is closed, and increment the photo request ID to cancel any ongoing photo loading tasks
        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            photoRequestId++;
            defaultPlaceholder?.Dispose();
            base.OnFormClosed(e);
        }

        // Train the ML.NET model using the training data from the database, and display the results of the training, loading, and a test prediction in a message box
        private async Task TrainMLModelAsync()
        {
            try
            {
                List<MatchTrainingData> trainingData =
                    await repo.LoadTrainingDataAsync();

                if (trainingData.Count == 0)
                {
                    MessageBox.Show(
                        "No usable training records were found.",
                        "ML.NET Training",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);

                    return;
                }

                bool trained = mlModel.TryTrain(
                    trainingData,
                    out string trainingMessage);

                if (!trained)
                {
                    MessageBox.Show(
                        trainingMessage,
                        "ML.NET Training",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);

                    return;
                }

                bool loaded = mlModel.LoadModel(
                    out string loadingMessage);

                if (!loaded)
                {
                    MessageBox.Show(
                        trainingMessage + Environment.NewLine +
                        loadingMessage,
                        "ML.NET Model Loading",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error);

                    return;
                }

                MatchPrediction prediction =
                    mlModel.Predict(trainingData[0]);

                string decision = prediction.PredictedLike
                    ? "LIKE"
                    : "DISLIKE";

                mlModelStatus =
                    "Shared ML.NET model trained using database history.";

                MessageBox.Show(
                    "DATABASE TRAINING RESULTS" +
                    Environment.NewLine + Environment.NewLine +
                    "Training records: " + trainingData.Count +
                    Environment.NewLine + Environment.NewLine +
                    trainingMessage +
                    Environment.NewLine + Environment.NewLine +
                    "MODEL LOADING:" +
                    Environment.NewLine +
                    loadingMessage +
                    Environment.NewLine + Environment.NewLine +
                    "TEST PREDICTION:" +
                    Environment.NewLine +
                    "Predicted decision: " + decision +
                    Environment.NewLine +
                    "Like probability: " +
                    prediction.Probability.ToString("P2"),
                    "ML.NET Training Results",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "ML.NET training failed: " + ex.Message,
                    "ML.NET Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        // Dispose of the loaded photos and clear the photo list, resetting the photo index to 0
        private void ClearPhotos()
        {
            pictureBoxPhoto.Image = null;
            foreach (Image img in photos) img.Dispose();
            photos.Clear();
            photoIndex = 0;
        }

        // Load the photos for the current match suggestion, or clear the photos if there is no current match
        private async Task LoadPhotosForCurrentAsync()
        {
            if (current == null)
            {
                ClearPhotos();
                ShowPhoto(0);
                return;
            }

            await LoadPhotosForUserAsync(current.Profile.UserId);
        }

        // Load the favourite photos for a specific user from the repository, and display them in the photo viewer, handling cancellation if a new request is made or the form is disposed
        private async Task LoadPhotosForUserAsync(int userId)
        {
            int requestId = ++photoRequestId;

            ClearPhotos();
            ShowPhoto(0);

            try
            {
                List<byte[]> data =
                    await repo.LoadFavouritePhotosAsync(userId);

                if (requestId != photoRequestId || IsDisposed)
                    return;

                foreach (byte[] bytes in data)
                {
                    using (MemoryStream ms = new MemoryStream(bytes))
                    using (Image img = Image.FromStream(ms))
                    {
                        photos.Add(new Bitmap(img));
                    }
                }

                ShowPhoto(0);
            }
            catch
            {

            }
        }

        // Create a default placeholder image with a circular background and a person icon, used when no photos are available for a match
        private static Image CreateDefaultPlaceholder(int width, int height)
        {
            Bitmap bitmap = new Bitmap(width, height);

            using (Graphics g = Graphics.FromImage(bitmap))
            using (GraphicsPath circlePath = new GraphicsPath())
            using (SolidBrush ringBrush = new SolidBrush(Color.White))
            using (SolidBrush backBrush = new SolidBrush(Color.FromArgb(229, 231, 235)))
            using (SolidBrush personBrush = new SolidBrush(Color.FromArgb(156, 163, 175)))
            {
                g.SmoothingMode = SmoothingMode.AntiAlias;

                int ring = 6;
                int size = Math.Min(width, height) - 20 - ring * 2;
                int left = (width - size) / 2;
                int top = (height - size) / 2;

                g.FillEllipse(ringBrush, left - ring, top - ring, size + ring * 2, size + ring * 2);

                Rectangle circle = new Rectangle(left, top, size, size);
                circlePath.AddEllipse(circle);
                g.FillPath(backBrush, circlePath);
                g.SetClip(circlePath);

                int headSize = size * 34 / 100;
                g.FillEllipse(personBrush, left + (size - headSize) / 2, top + size * 20 / 100, headSize, headSize);

                int bodyWidth = size * 64 / 100;
                g.FillEllipse(personBrush, left + (size - bodyWidth) / 2, top + size * 60 / 100, bodyWidth, size * 56 / 100);

                g.ResetClip();
            }

            return bitmap;
        }

        // Show the photo at the specified index in the photo viewer, or display a default placeholder if no photos are available
        private void ShowPhoto(int index)
        {
            if (photos.Count == 0)
            {
                if (defaultPlaceholder == null)
                    defaultPlaceholder = CreateDefaultPlaceholder(pictureBoxPhoto.Width, pictureBoxPhoto.Height);

                pictureBoxPhoto.Image = defaultPlaceholder;
                labelPhotoCounter.Text = "No photos";
                buttonPrevPhoto.Visible = false;
                buttonNextPhoto.Visible = false;
                return;
            }

            photoIndex = Math.Max(0, Math.Min(index, photos.Count - 1));
            pictureBoxPhoto.Image = photos[photoIndex];
            labelPhotoCounter.Text = (photoIndex + 1) + " / " + photos.Count;

            buttonPrevPhoto.Visible = photos.Count > 1;
            buttonNextPhoto.Visible = photos.Count > 1;
            buttonPrevPhoto.Enabled = photoIndex > 0;
            buttonNextPhoto.Enabled = photoIndex < photos.Count - 1;
        }

        // Handle the click event for the previous photo button, showing the previous photo in the list
        private void buttonPrevPhoto_Click(object sender, EventArgs e)
        {
            ShowPhoto(photoIndex - 1);
        }

        // Handle the click event for the next photo button, showing the next photo in the list
        private void buttonNextPhoto_Click(object sender, EventArgs e)
        {
            ShowPhoto(photoIndex + 1);
        }

        // Handle the click event for the like button, performing the like action for the current match or incoming request
        private async void buttonLike_Click(object sender, EventArgs e)
        {
            if (incomingRequestMode)
                await ActOnIncomingRequestAsync(true);
            else
                await ActAsync(true);
        }

        // Handle the click event for the pass button, performing the pass action for the current match or incoming request
        private async void buttonPass_Click(object sender, EventArgs e)
        {
            if (incomingRequestMode)
                await ActOnIncomingRequestAsync(false);
            else
                await ActAsync(false);
        }

        // Handle the click event for the go back button, closing the form
        private void buttonGoBack_Click(object sender, EventArgs e)
        {
            Close();
        }

        // Configure the photo navigation buttons to have a circular shape by creating a rounded region for each button
        private void MakePhotoArrowCircular(RoundedButton button)
        {
            using (GraphicsPath path = RoundedPanel.CreateRoundedPath(
                new Rectangle(0, 0, button.Width, button.Height), 18))
            {
                button.Region = new Region(path);
            }
        }

        // Configure the location icon to be displayed on top of the rounded panel card
        private void ConfigureLocationIcon()
        {
            labelLocationIcon.Visible = false;

            PictureBox locationPicture = new PictureBox
            {
                Name = "pictureBoxLocationIcon",
                Location = labelLocationIcon.Location,
                Size = labelLocationIcon.Size,
                SizeMode = PictureBoxSizeMode.Zoom,
                Image = Properties.Resources.location_pin,
                BackColor = Color.Transparent
            };

            roundedPanelCard.Controls.Add(locationPicture);
            locationPicture.BringToFront();
        }
    }
}