using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using DateConnect.DataStructures;
using DateConnect.MachineLearning;
using DateConnect.Matching;
using DateConnect.Data;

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

        private static readonly Color Burgundy = Color.FromArgb(139, 30, 63);
        private static readonly Color SoftPink = Color.FromArgb(248, 222, 230);

        public MatchingSystemForm(int userId, MatchRepository repository)
        {
            if (repository == null)
                throw new ArgumentNullException("repository");

            InitializeComponent();

            dbUserId = userId;
            repo = repository;

            SetButtonsEnabled(false);
            ShowPhoto(0);

            Load += async (s, e) => await LoadMatchingDataAsync();
        }

        public MatchingSystemForm(
            int userId,
            int requestId,
            int senderUserId,
            MatchRepository repository)
        {
            if (repository == null)
                throw new ArgumentNullException("repository");

            InitializeComponent();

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

        private async Task LoadMatchingDataAsync()
        {
            try
            {
                viewer = await repo.LoadProfileAsync(dbUserId);

                if (viewer == null)
                {
                    MessageBox.Show("Create your profile first, then try matching.");
                    ShowEmptyState("Create your profile first",
                        "Add your details in My Profile, then come back to start matching.");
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

        private static string GetGenderIcon(string gender)
        {
            string genderLower = gender.Trim().ToLower();

            if (genderLower.StartsWith("f"))
                return "\u2640";

            if (genderLower.StartsWith("m"))
                return "\u2642";

            return "\u2022";
        }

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

        private void ShowEmptyState(string title, string text)
        {
            labelEmptyTitle.Text = title;
            labelEmptyText.Text = text;
            panelEmpty.Visible = true;
            panelEmpty.BringToFront();
            SetButtonsEnabled(false);
        }

        private void SetButtonsEnabled(bool enabled)
        {
            buttonLike.Enabled = enabled;
            buttonPass.Enabled = enabled;
        }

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

        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            photoRequestId++;
            base.OnFormClosed(e);
        }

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

        private void ClearPhotos()
        {
            pictureBoxPhoto.Image = null;
            foreach (Image img in photos) img.Dispose();
            photos.Clear();
            photoIndex = 0;
        }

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

        private void ShowPhoto(int index)
        {
            if (photos.Count == 0)
            {
                pictureBoxPhoto.Image = Properties.Resources.profile_placeholder;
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

        private void buttonPrevPhoto_Click(object sender, EventArgs e)
        {
            ShowPhoto(photoIndex - 1);
        }

        private void buttonNextPhoto_Click(object sender, EventArgs e)
        {
            ShowPhoto(photoIndex + 1);
        }

        private async void buttonLike_Click(object sender, EventArgs e)
        {
            if (incomingRequestMode)
                await ActOnIncomingRequestAsync(true);
            else
                await ActAsync(true);
        }

        private async void buttonPass_Click(object sender, EventArgs e)
        {
            if (incomingRequestMode)
                await ActOnIncomingRequestAsync(false);
            else
                await ActAsync(false);
        }

        private void buttonGoBack_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}