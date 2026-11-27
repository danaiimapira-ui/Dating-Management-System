using System;
using System.Drawing;
using System.Windows.Forms;
using DateConnect.DataStructures;
using DateConnect.Matching;

namespace DateConnect
{
    /// <summary>
    /// Plain test screen for the matching algorithm (no styling, built entirely in code).
    /// It shows one suggested profile at a time with the score breakdown, lets the user like or pass,
    /// and displays how the ranking and the learned preferences change after each action.
    /// All data comes from the database through MatchRepository.
    /// </summary>
    public class MatchTestForm : Form
    {
        // ---------- Controls ----------
        // Text boxes: the viewer's own details (top left, read only), the suggestion card,
        // the live ranking and the learned-weights panel (right side).
        private TextBox txtAge, txtMin, txtMax, txtInterests, txtBio, txtCard, txtRanking, txtAffinity;
        private Button btnStart, btnLike, btnPass;

        // ---------- State ----------
        private MatchEngine engine;                      // scores candidates and hands out the best one at a time
        private ScoredMatch current;                     // the suggestion currently shown on the card
        private MatchProfile viewer;                     // the logged-in user, who is looking at suggestions
        private DynamicArray<MatchProfile> candidates;   // every profile that could be suggested
        private readonly MatchRepository repo;           // database access
        private readonly int dbUserId;                   // logged-in user's id

        // ---------- Constructor ----------
        // Loads the logged-in user's profile, all other profiles, and their saved likes/passes,
        // then shows the first suggestion.
        public MatchTestForm(int userId, MatchRepository repository)
        {
            if (repository == null) throw new ArgumentNullException("repository");
            dbUserId = userId;
            repo = repository;

            Text = "Matching (live data)";
            Size = new Size(1000, 720);
            StartPosition = FormStartPosition.CenterScreen;
            BuildUi();

            try
            {
                viewer = repo.LoadProfile(userId);
                if (viewer == null)
                {
                    // No profile row for this account yet, so there is nothing to match from
                    MessageBox.Show("Create your profile first, then try matching.");
                    btnStart.Enabled = false;
                    return;
                }

                // Show the viewer's own details in the boxes at the top (read only)
                txtAge.Text = viewer.Age.ToString();
                txtMin.Text = viewer.MinAgePref.ToString();
                txtMax.Text = viewer.MaxAgePref.ToString();
                txtInterests.Text = viewer.Interests;
                txtBio.Text = viewer.Bio;

                // Load every profile, then replay past likes/passes so the learning is restored
                candidates = repo.LoadAllProfiles();
                engine = new MatchEngine(viewer, candidates);
                engine.LoadHistory(repo.LoadActions(userId));
                ShowNext();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Could not load matches: " + ex.Message);
            }
        }

        // ---------- UI ----------
        // Creates and positions all controls in code (no designer file needed).
        private void BuildUi()
        {
            // Viewer details (top left). They show the real profile, so they cannot be edited here.
            AddLabel("Your age", 10, 12); txtAge = AddBox("", 110, 10, 60);
            AddLabel("Pref. min", 190, 12); txtMin = AddBox("", 260, 10, 50);
            AddLabel("Pref. max", 330, 12); txtMax = AddBox("", 400, 10, 50);
            AddLabel("Interests", 10, 42); txtInterests = AddBox("", 110, 40, 340);
            AddLabel("Bio", 10, 72);
            txtBio = AddBox("", 110, 70, 340, 60, true);
            txtAge.ReadOnly = true;
            txtMin.ReadOnly = true;
            txtMax.ReadOnly = true;
            txtInterests.ReadOnly = true;
            txtBio.ReadOnly = true;

            // Start / Reset: clears this user's saved likes/passes and starts again (handy for demos)
            btnStart = new Button { Text = "Start / Reset", Location = new Point(110, 140), Size = new Size(120, 28) };
            btnStart.Click += (s, e) => StartMatching();
            Controls.Add(btnStart);

            // Card showing the current suggestion and its score breakdown (read only)
            AddLabel("Current suggestion", 10, 185);
            txtCard = AddBox("", 10, 205, 440, 250, true);
            txtCard.ReadOnly = true;

            // Like / Pass buttons start disabled until there is a suggestion to act on
            btnLike = new Button { Text = "Like", Location = new Point(10, 465), Size = new Size(120, 32), Enabled = false };
            btnPass = new Button { Text = "Pass", Location = new Point(140, 465), Size = new Size(120, 32), Enabled = false };
            btnLike.Click += (s, e) => Act(true);
            btnPass.Click += (s, e) => Act(false);
            Controls.Add(btnLike);
            Controls.Add(btnPass);

            // Live ranking of everyone still left (for testing/demo, not part of the real user screen)
            AddLabel("Live ranking of remaining profiles (final | base | learning)", 470, 12);
            txtRanking = AddBox("", 470, 32, 500, 300, true);
            txtRanking.ReadOnly = true;
            txtRanking.Font = new Font("Consolas", 9);   // monospaced so the columns line up

            // Shows the interest weights the algorithm has learned from likes and passes
            AddLabel("What the algorithm has learned", 470, 345);
            txtAffinity = AddBox("", 470, 365, 500, 300, true);
            txtAffinity.ReadOnly = true;
            txtAffinity.Font = new Font("Consolas", 9);
        }

        // Small helper: adds a text label at a position
        private void AddLabel(string text, int x, int y)
        {
            Controls.Add(new Label { Text = text, Location = new Point(x, y), AutoSize = true });
        }

        // Small helper: adds a text box (optionally multi-line with a scroll bar) and returns it
        private TextBox AddBox(string text, int x, int y, int w, int h = 23, bool multiline = false)
        {
            TextBox t = new TextBox { Text = text, Location = new Point(x, y), Size = new Size(w, h), Multiline = multiline };
            if (multiline) t.ScrollBars = ScrollBars.Vertical;
            Controls.Add(t);
            return t;
        }

        // ---------- Logic ----------
        // Handles the Start / Reset button: forgets the saved likes/passes and starts again.
        private void StartMatching()
        {
            try
            {
                repo.ClearActions(dbUserId);
                engine = new MatchEngine(viewer, candidates);
                ShowNext();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Could not reset: " + ex.Message);
            }
        }

        // Handles Like (liked = true) and Pass (liked = false).
        private void Act(bool liked)
        {
            if (current == null) return;

            // Save the action to the database first; stop if saving fails
            try { repo.SaveAction(dbUserId, current.Profile.UserId, liked); }
            catch (Exception ex) { MessageBox.Show("Could not save: " + ex.Message); return; }

            // Let the engine learn from it (updates the preferences and re-scores everyone), then show the next profile
            if (liked) engine.Like(current); else engine.Pass(current);
            ShowNext();
        }

        // Takes the best remaining profile from the engine and displays it,
        // then refreshes the ranking and learned-weights panels.
        private void ShowNext()
        {
            current = engine.NextSuggestion();
            if (current == null)
            {
                // Nobody left to suggest: show a message and disable the buttons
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
        }

        // Formats a 0..1 score as a percentage, or explains that it could not be computed
        private static string Pct(double? v)
        {
            return v.HasValue ? (v.Value * 100).ToString("0.0") + "%" : "n/a (missing data)";
        }

        // Builds the text of the suggestion card: public profile details, the final score,
        // the base score and each factor (interests, age, location, bio), and the learning score.
        // Only public information is shown (place name and rounded distance, never coordinates).
        private static string Describe(ScoredMatch m)
        {
            string nl = Environment.NewLine;
            MatchProfile p = m.Profile;
            return p.Name + ", " + p.Age + nl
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
                 + (m.UsedLearning ? " (USED)" : " (not used yet - cold start)");
        }

        // Rewrites the ranking box: everyone still eligible, best first.
        // Columns are: final score | base score | learning score.
        // Used to show (and screenshot) how likes and passes change the order.
        private void RefreshRanking()
        {
            DynamicArray<ScoredMatch> ranking = engine.PreviewRanking();
            string nl = Environment.NewLine;
            string s = "";
            for (int i = 0; i < ranking.Count; i++)
            {
                ScoredMatch m = ranking[i];
                s += (i + 1).ToString().PadLeft(2) + ". " + m.Profile.Name.PadRight(14)
                   + m.FinalScore.ToString("0.0").PadLeft(6) + " |"
                   + m.Compat.BaseScore.ToString("0.0").PadLeft(6) + " |"
                   + m.AffinityScore.ToString("0.0").PadLeft(6) + nl;
            }
            txtRanking.Text = s;
        }

        // Rewrites the learned-weights box: how many actions so far and the weight of each interest
        // (positive = the user tends to like it, negative = the user tends to pass on it).
        private void RefreshAffinity()
        {
            string nl = Environment.NewLine;
            AffinityProfile a = engine.Affinity;
            string s = "Actions so far: " + a.ActionCount + "  (learning starts at " + MatchEngine.ColdStartThreshold + ")" + nl + nl;
            s += "Interest weights:" + nl;
            DynamicArray<string> keys = a.Interests.Keys();
            for (int i = 0; i < keys.Count; i++)
                s += "  " + a.LabelFor(keys[i]).PadRight(14) + a.Interests.GetOrDefault(keys[i]).ToString("0.0") + nl;
            txtAffinity.Text = s;
        }
    }
}