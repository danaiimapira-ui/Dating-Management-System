using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Threading.Tasks;
using System.Windows.Forms;
using DateConnect.DataStructures;
using DateConnect.MachineLearning;
using DateConnect.Matching;

namespace DateConnect
{
    /// <summary>
    /// Matching screen, built entirely in code. Shows one suggested profile at a time with a
    /// photo carousel of the candidate's favourite photos and the score breakdown. The user can
    /// like or pass, and the ranking and learned preferences update after each action.
    /// All data comes from the database through MatchRepository.
    /// </summary>
    public class MatchingSystemForm : Form
    {
        // ---------- Controls ----------
        // Photo carousel (top left)
        private PictureBox picPhoto;
        private Button btnPrevPhoto, btnNextPhoto;
        private Label lblPhotoCounter;

        // Suggestion card, live ranking and learned-weights panels
        private TextBox txtCard, txtRanking, txtAffinity;
        private Button btnStart, btnLike, btnPass, btnTestML;

        // ---------- Photo state ----------
        private readonly List<Image> photos = new List<Image>();
        private int photoIndex;
        private int photoRequestId;   // used to ignore photo loads that finished too late

        // ---------- Matching state ----------
        private MatchEngine engine;                      // scores candidates and hands out the best one
        private ScoredMatch current;                     // suggestion currently on screen
        private MatchProfile viewer;                     // the logged-in user
        private DynamicArray<MatchProfile> candidates;   // every profile that could be suggested
        private readonly MatchRepository repo;
        private readonly int dbUserId;                   // logged-in user's id

        private readonly MatchPredictionModel mlModel = new MatchPredictionModel();
        private string mlModelStatus = "Not checked";

        // ---------- Constructor ----------
        public MatchingSystemForm(int userId, MatchRepository repository)
        {
            if (repository == null)
                throw new ArgumentNullException("repository");

            dbUserId = userId;
            repo = repository;

            Text = "Matching (live data)";
            Size = new Size(1000, 720);
            StartPosition = FormStartPosition.CenterScreen;

            BuildUi();

            // Buttons stay disabled until the data has loaded.
            btnStart.Enabled = false;
            btnLike.Enabled = false;
            btnPass.Enabled = false;

            Load += async (s, e) => await LoadMatchingDataAsync();
        }

        // Loads the viewer, candidates, ML model and previous actions, then shows the first suggestion.
        private async Task LoadMatchingDataAsync()
        {
            try
            {
                viewer = await repo.LoadProfileAsync(dbUserId);

                if (viewer == null)
                {
                    MessageBox.Show("Create your profile first, then try matching.");
                    return;
                }

                candidates = await repo.LoadAllProfilesAsync();

                mlModel.LoadModel(out string modelMessage);
                mlModelStatus = modelMessage;

                engine = new MatchEngine(viewer, candidates, new WeightedMatchingStrategy(), mlModel);

                // Restore earlier likes/passes so seen profiles are not suggested again.
                DynamicArray<MatchAction> previousActions =
                    await repo.LoadActionsAsync(dbUserId);

                engine.LoadHistory(previousActions);

                ShowNext();
                btnStart.Enabled = true;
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

        // ---------- UI ----------
        private void BuildUi()
        {
            // Photo carousel: shows the CANDIDATE's favourite photos.
            picPhoto = new PictureBox
            {
                Location = new Point(10, 10),
                Size = new Size(440, 230),
                SizeMode = PictureBoxSizeMode.Zoom,
                BackColor = Color.Black,
                BorderStyle = BorderStyle.FixedSingle
            };
            Controls.Add(picPhoto);

            btnPrevPhoto = new Button { Text = "◀", Location = new Point(10, 245), Size = new Size(50, 26), Enabled = false };
            btnNextPhoto = new Button { Text = "▶", Location = new Point(400, 245), Size = new Size(50, 26), Enabled = false };
            lblPhotoCounter = new Label
            {
                Location = new Point(70, 249),
                Size = new Size(320, 20),
                TextAlign = ContentAlignment.MiddleCenter
            };

            // Browsing photos is separate from Like/Pass, so it never records a decision.
            btnPrevPhoto.Click += (s, e) => ShowPhoto(photoIndex - 1);
            btnNextPhoto.Click += (s, e) => ShowPhoto(photoIndex + 1);
            Controls.Add(btnPrevPhoto);
            Controls.Add(btnNextPhoto);
            Controls.Add(lblPhotoCounter);

            // Start / Reset clears this user's saved likes/passes (handy for demos).
            btnStart = new Button { Text = "Start / Reset", Location = new Point(110, 280), Size = new Size(120, 28) };
            btnStart.Click += async (s, e) => await StartMatchingAsync();
            Controls.Add(btnStart);

            // Development only: trains and tests the ML.NET model with artificial data.
            btnTestML = new Button { Text = "Test ML", Location = new Point(240, 280), Size = new Size(120, 28) };
            btnTestML.Click += (s, e) => TestMLModel();
            Controls.Add(btnTestML);

            // Read-only card with the current suggestion and its score breakdown
            AddLabel("Current suggestion", 10, 315);
            txtCard = AddBox("", 10, 335, 440, 170, true);
            txtCard.ReadOnly = true;

            btnLike = new Button { Text = "Like", Location = new Point(10, 515), Size = new Size(120, 32), Enabled = false };
            btnPass = new Button { Text = "Pass", Location = new Point(140, 515), Size = new Size(120, 32), Enabled = false };
            btnLike.Click += async (s, e) => await ActAsync(true);
            btnPass.Click += async (s, e) => await ActAsync(false);
            Controls.Add(btnLike);
            Controls.Add(btnPass);

            // Testing/demo panels on the right
            AddLabel("Live ranking of remaining profiles (final | base | learning)", 470, 12);
            txtRanking = AddBox("", 470, 32, 500, 300, true);
            txtRanking.ReadOnly = true;
            txtRanking.Font = new Font("Consolas", 9);   // monospaced so the columns line up

            AddLabel("What the algorithm has learned", 470, 345);
            txtAffinity = AddBox("", 470, 365, 500, 300, true);
            txtAffinity.ReadOnly = true;
            txtAffinity.Font = new Font("Consolas", 9);
        }

        private void AddLabel(string text, int x, int y)
        {
            Controls.Add(new Label { Text = text, Location = new Point(x, y), AutoSize = true });
        }

        private TextBox AddBox(string text, int x, int y, int w, int h = 23, bool multiline = false)
        {
            TextBox t = new TextBox { Text = text, Location = new Point(x, y), Size = new Size(w, h), Multiline = multiline };
            if (multiline) t.ScrollBars = ScrollBars.Vertical;
            Controls.Add(t);
            return t;
        }

        // ---------- Matching logic ----------
        // Deletes the saved likes/passes and starts again with a fresh engine.
        private async Task StartMatchingAsync()
        {
            btnStart.Enabled = false;
            btnLike.Enabled = false;
            btnPass.Enabled = false;

            try
            {
                await repo.ClearActionsAsync(dbUserId);
                engine = new MatchEngine(viewer, candidates, new WeightedMatchingStrategy(), mlModel);
                ShowNext();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Could not reset: " + ex.Message,
                    "Reset Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
            finally
            {
                btnStart.Enabled = true;
            }
        }

        // Saves a Like (liked = true) or Pass (liked = false), then moves to the next suggestion.
        private async Task ActAsync(bool liked)
        {
            if (current == null) return;

            // Disable both buttons so a double click cannot save twice.
            btnLike.Enabled = false;
            btnPass.Enabled = false;

            try
            {
                await repo.SaveActionAsync(dbUserId, current.Profile.UserId, liked);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    ex.ToString(),
                    "Detailed Save Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);

                // Let the user try again.
                btnLike.Enabled = true;
                btnPass.Enabled = true;
                return;
            }

            if (liked)
                engine.Like(current);
            else
                engine.Pass(current);

            ShowNext();
        }

        // Shows the best remaining profile and refreshes the photos, ranking and learned weights.
        private void ShowNext()
        {
            current = engine.NextSuggestion();

            if (current == null)
            {
                txtCard.Text = "No more suggestions.";
                btnLike.Enabled = false;
                btnPass.Enabled = false;
            }
            else
            {
                txtCard.Text = Describe(current);
                btnLike.Enabled = true;
                btnPass.Enabled = true;
            }

            RefreshRanking();
            RefreshAffinity();

            // Reloads the carousel for the new candidate (back to photo 1).
            _ = LoadPhotosForCurrentAsync();
        }

        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            photoRequestId++;   // cancels any photo load still in progress
            ClearPhotos();
            base.OnFormClosed(e);
        }

        // Formats a 0..1 score as a percentage, or explains that it could not be computed.
        private static string Pct(double? v)
        {
            return v.HasValue ? (v.Value * 100).ToString("0.0") + "%" : "n/a (missing data)";
        }

        // Builds the text shown on the suggestion card.
        private static string Describe(ScoredMatch m)
        {
            string nl = Environment.NewLine;
            MatchProfile p = m.Profile;

            string mlPrediction;

            if (m.MlProbability.HasValue)
            {
                mlPrediction = (m.MlProbability.Value * 100).ToString("0.0") + "%";
            }
            else if (!string.IsNullOrWhiteSpace(m.MlPredictionMessage))
            {
                mlPrediction = "Prediction failed: " + m.MlPredictionMessage;
            }
            else
            {
                mlPrediction = "Not available (no trained model)";
            }

            return p.Name + ", " + p.Age + nl
                 + "Gender: " + p.Gender + nl
                 + "Interests: " + p.Interests + nl
                 + "Bio: " + p.Bio + nl + nl
                 + "COMPATIBILITY: " + m.FinalScore.ToString("0.0") + "%" + nl
                 + "  Base score: " + m.Compat.BaseScore.ToString("0.0") + nl
                 + "    Interests: " + Pct(m.Compat.InterestScore) + "  (shared: " + m.Compat.SharedInterests + ")" + nl
                 + "    Age:       " + Pct(m.Compat.AgeScore) + nl
                 + "    Location:  " + Pct(m.Compat.LocationScore)
                   + (m.Compat.DistanceKm.HasValue ? "  (about " + m.Compat.DistanceKm.Value.ToString("0") + " km away, " + p.LocationName + ")" : "") + nl
                 + "    Bio:       " + Pct(m.Compat.BioScore) + nl
                 + "  Learning score: " + m.AffinityScore.ToString("0.0")
                 + (m.UsedLearning ? " (USED)" : " (not used yet - cold start)") + nl
                 + "  ML.NET Like probability: " + mlPrediction;
        }

        // Rewrites the ranking box: everyone still eligible, best first.
        // Columns: final score | base score | learning score | ML like probability.
        private void RefreshRanking()
        {
            DynamicArray<ScoredMatch> ranking = engine.PreviewRanking();

            string nl = Environment.NewLine;
            string s = "";

            s += "PROFILE         FINAL |  BASE | LEARN | ML LIKE" + nl;
            s += "------------------------------------------------" + nl;

            for (int i = 0; i < ranking.Count; i++)
            {
                ScoredMatch m = ranking[i];

                string mlProbability;

                if (m.MlProbability.HasValue)
                {
                    mlProbability = (m.MlProbability.Value * 100).ToString("0.0") + "%";
                }
                else if (!string.IsNullOrWhiteSpace(m.MlPredictionMessage))
                {
                    mlProbability = "ERROR";
                }
                else
                {
                    mlProbability = "N/A";
                }

                s += (i + 1).ToString().PadLeft(2) + ". "
                   + m.Profile.Name.PadRight(14)
                   + m.FinalScore.ToString("0.0").PadLeft(6) + " |"
                   + m.Compat.BaseScore.ToString("0.0").PadLeft(6) + " |"
                   + m.AffinityScore.ToString("0.0").PadLeft(6) + " |"
                   + mlProbability.PadLeft(7) + nl;
            }

            txtRanking.Text = s;
        }

        // Rewrites the learned-weights box. A positive weight means the user tends to like
        // that interest, a negative weight means they tend to pass on it.
        private void RefreshAffinity()
        {
            string nl = Environment.NewLine;
            AffinityProfile a = engine.Affinity;
            string s = "Actions so far: " + a.ActionCount + "  (learning starts at " + MatchEngine.ColdStartThreshold + ")" + nl + nl;
            s += "ML.NET model: " + mlModelStatus + nl + nl;
            s += "Interest weights:" + nl;

            DynamicArray<string> keys = a.Interests.Keys();
            for (int i = 0; i < keys.Count; i++)
                s += "  " + a.LabelFor(keys[i]).PadRight(14) + a.Interests.GetOrDefault(keys[i]).ToString("0.0") + nl;

            txtAffinity.Text = s;
        }

        // ---------- ML.NET testing (development only) ----------
        // Creates 50 artificial Likes (high scores) and 50 artificial Passes (low scores).
        private List<MatchTrainingData> CreateTemporaryTrainingData()
        {
            List<MatchTrainingData> trainingData = new List<MatchTrainingData>();
            Random random = new Random(1);

            for (int i = 0; i < 50; i++)
            {
                MatchTrainingData record = new MatchTrainingData();

                record.InterestScore = 0.55f + (float)random.NextDouble() * 0.45f;
                record.AgeScore = 0.55f + (float)random.NextDouble() * 0.45f;
                record.BioScore = 0.55f + (float)random.NextDouble() * 0.45f;
                record.LocationScore = 0.55f + (float)random.NextDouble() * 0.45f;
                record.Liked = true;

                trainingData.Add(record);
            }

            for (int i = 0; i < 50; i++)
            {
                MatchTrainingData record = new MatchTrainingData();

                record.InterestScore = (float)random.NextDouble() * 0.45f;
                record.AgeScore = (float)random.NextDouble() * 0.45f;
                record.BioScore = (float)random.NextDouble() * 0.45f;
                record.LocationScore = (float)random.NextDouble() * 0.45f;
                record.Liked = false;

                trainingData.Add(record);
            }

            return trainingData;
        }

        // Trains, saves, reloads and tests the ML.NET model, then reports the results.
        private void TestMLModel()
        {
            try
            {
                List<MatchTrainingData> trainingData = CreateTemporaryTrainingData();

                bool trained = mlModel.TryTrain(trainingData, out string trainingMessage);

                if (!trained)
                {
                    MessageBox.Show(trainingMessage);
                    return;
                }

                bool loaded = mlModel.LoadModel(out string loadingMessage);

                if (!loaded)
                {
                    MessageBox.Show(trainingMessage + Environment.NewLine + loadingMessage);
                    return;
                }

                // A strong match, which the model should predict as a Like.
                MatchTrainingData testRecord = new MatchTrainingData();

                testRecord.InterestScore = 0.90f;
                testRecord.AgeScore = 0.85f;
                testRecord.BioScore = 0.80f;
                testRecord.LocationScore = 0.90f;

                MatchPrediction prediction = mlModel.Predict(testRecord);
                string decision = prediction.PredictedLike ? "LIKE" : "PASS";

                mlModelStatus = "Temporary model trained and loaded successfully.";
                RefreshAffinity();

                MessageBox.Show(
                    trainingMessage +
                    Environment.NewLine + Environment.NewLine +
                    "MODEL LOADING:" +
                    Environment.NewLine +
                    loadingMessage +
                    Environment.NewLine + Environment.NewLine +
                    "TEST PREDICTION:" +
                    Environment.NewLine +
                    "Decision: " + decision +
                    Environment.NewLine +
                    "Like probability: " +
                    prediction.Probability.ToString("P2"),
                    "ML.NET Test Results",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "ML.NET test failed: " + ex.Message,
                    "ML.NET Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        // ---------- Photo carousel ----------
        // Disposes the loaded photos and empties the carousel.
        private void ClearPhotos()
        {
            picPhoto.Image = null;   // detach first; the shared placeholder resource must not be disposed
            foreach (Image img in photos) img.Dispose();
            photos.Clear();
            photoIndex = 0;
        }

        // Loads the favourite photos of the current CANDIDATE (not the logged-in user).
        private async Task LoadPhotosForCurrentAsync()
        {
            int requestId = ++photoRequestId;
            ClearPhotos();
            ShowPhoto(0);   // shows the placeholder while loading

            if (current == null) return;

            try
            {
                List<byte[]> data = await repo.LoadFavouritePhotosAsync(current.Profile.UserId);

                // Discard the result if the suggestion changed or the form closed in the meantime.
                if (requestId != photoRequestId || IsDisposed) return;

                foreach (byte[] bytes in data)
                {
                    // Copy into a Bitmap so the image does not depend on the stream.
                    using (MemoryStream ms = new MemoryStream(bytes))
                    using (Image img = Image.FromStream(ms))
                        photos.Add(new Bitmap(img));
                }

                ShowPhoto(0);
            }
            catch
            {
                // Keep the placeholder if the photos cannot be loaded.
            }
        }

        // Shows the photo at the given position and updates the counter and arrows.
        private void ShowPhoto(int index)
        {
            if (photos.Count == 0)
            {
                picPhoto.Image = Properties.Resources.profile_placeholder;
                lblPhotoCounter.Text = "No photos";
                btnPrevPhoto.Enabled = btnNextPhoto.Enabled = false;
                return;
            }

            photoIndex = Math.Max(0, Math.Min(index, photos.Count - 1));
            picPhoto.Image = photos[photoIndex];
            lblPhotoCounter.Text = (photoIndex + 1) + " / " + photos.Count;
            btnPrevPhoto.Enabled = photoIndex > 0;
            btnNextPhoto.Enabled = photoIndex < photos.Count - 1;
        }
    }
}