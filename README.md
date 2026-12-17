# Dating-Management-System

1. Introduction

DateConnect is a desktop dating management application developed in C# with Windows Forms, Entity Framework Core and Microsoft SQL Server. Users can login or register, manage their profile, search for other users, view search history, receive personalised match recommendations, view mutual matches, play games, send messages, share Moments, receive notifications and chat with the Ask Cupid assistant. Users can also block and report other users, report posts and manage their account settings. Administrators can manage users, review reports, monitor activity, view insights for machine learning, safety and statistic trends, and use an AI administration assistant.

2. System Requirements

- Microsoft Windows.
- Visual Studio 2022 (or newer version) with the .NET desktop development workload.
- .NET SDK matching the target framework specified in DateConnect.csproj.
- Microsoft SQL Server Database Engine and SQL Server Management Studio (SSMS).
- Git, if cloning the repository using Git.
- Internet connection for online AI and location searches.
- A valid Gemini API key for online Cupid responses and the administrative AI assistant.

## NuGet Packages that need to be installed in Visual Studio
- Microsoft.Data.SqlClient
- Microsoft.EntityFrameworkCore.SqlServer
- Microsoft.EntityFrameworkCore.Tools
- Microsoft.ML.TensorFlow
- Microsoft.ML.Vision
- Microsoft.ML
- MSTest

### How to Install NuGet Packages

1. Open the solution in Visual Studio.
2. Right-click the **DateConnect** project in Solution Explorer and select **Manage NuGet Packages**.
3. Open the **Browse** tab, search for each package and click **Install**.
4. For **MSTest**, repeat the steps on the **DateConnect.Tests** project.

Visual Studio downloads the NuGet packages automatically on the first build. If it does not, right-click the solution and select **Restore NuGet Packages** to download all the packages.

3. Database Setup

- Open SQL Server Management Studio (SSMS) and connect to localhost.
- Create a new database called DateConnectDB if it does not already exist. The supplied schema script starts with USE DateConnectDB.
- Navigate to the Database folder in the repository.
- Dating_System_Database.sql creates the DateConnectDB database automatically if it does not already exist.
- If the script shows an error saying the database does not exist, create it manually first: in SSMS, right-click Databases > New Database, name it DateConnectDB, click OK, then run the script again.
- Open each script in SSMS (File > Open > File) and click Execute. For Test_Login_Users.sql and SampleData.sql, select DateConnectDB from the database drop-down list in the toolbar before executing.

   - Dating_System_Database.sql – creates all required tables and administrator account.
   - Test_Login_Users.sql – Adds locations, test users with profiles and gender preferences, likes, matches, messages, reports and activity log entries.
   - SampleData.sql – inserts sample data.

4. Gemini API key (Cupid chatbot and admin assistant)

The Cupid chatbot and the admin assistant use Google's Gemini API. Without a key the app still works, but these two assistants show as offline.

How to get API key:
- Go to Google AI Studio: https://aistudio.google.com/app/apikey and sign in with a Google account.
- Click Create API key (choose or create a project if asked).
- Copy the key.

## Create .env file:

1. In Solution Explorer, right-click the DateConnect project and select Add > New Item.
2. Select Text File, name the file .env and click Add.
3. Open the file and add the following line: GEMINI_API_KEY=PASTE_YOUR_GEMINI_API_KEY_HERE
4. Replace PASTE_YOUR_GEMINI_API_KEY_HERE with your Gemini API key.
5. Save the file by pressing Ctrl + S.
6. Select the .env file in Solution Explorer and press F4 to open its properties.
7. Set Copy to Output Directory to Copy if newer.

Note: The .env.example file is provided as a template. You can open the file, copy its the contents into .env and add your API key there.

Ensure that the file is named .env, not .env.txt. Do not commit or upload the .env file containing your API key to GitHub.

5. Logging in

- Test users (from Test_Login_Users.sql): use the username, for example priya.r, kevin.l or sam.b with the password Test@123.
- Users from SampleData.sql are for browsing only and cannot log in.
- Admin: 
Username: admin,
Password: Admin123@ (This account is created by Dating_System_Database.sql and opens the admin dashboard)

6. How to Compile and Run the Application

- Clone the GitHub repository in Visual Studio.
- Open the solution (.slnx) file in Visual Studio.
- Restore the required NuGet packages by right-clicking the solution and selecting Restore NuGet Packages if required.
- Ensure the database has been created and the connection string is configured correctly.
- Select DateConnect as the startup project.
- Select Build > Build Solution or press Ctrl + Shift + B.
- Configure the .env file as described above if using online AI features.
- Press F5 or click Start to run the application.

7. Running the Unit Tests

The unit tests are in the DateConnect.Tests project and use MSTest. 

Using Visual Studio:
- Open the DateConnect solution (.slnx) in Visual Studio.
- In the top menu, click Test.
- Select Test Explorer.
- Click Run All Tests.
- The test results will appear in Test Explorer, showing which tests passed or failed.

8. How to Use the Application

## User Interface

8.1 Registration and Login
- Click Register, fill in your details and create an account.
- Log in with your username/email address and password. After 5 failed attempts the account is locked for 1 minute. 
- Use Forgot Password at login to reset your password.

8.2 Profile Management
- Open your profile and select Edit Profile to update your name, age, gender, location, interests, biography, preferred age range and gender preferences.
- Upload, change or delete your profile picture. Add or delete gallery photos and mark photos as favourites.
- Save your changes.

8.3 Search Users
- Open Search users and search by name, age, gender, location or interests.
- Click a result to view the user's profile.
- Open Search history to see recent and past searches and to clear history.

8.4 Matching
- Click Start matching to see recommended profiles ranked by compatibility.
- Click Like or Pass.
- A mutual match is created when two users like each other.

8.5 Viewing a Profile
- View the user's personal information, biography, interests and photos.
- Click Like to send a match request or Liked to cancel a sent request.
- Select Like back or Decline to respond to a received match request.
- If a mutual match exists, select Send message or Unmatch.
- Use the More menu to block, unblock or report the user.

8.6 My Mutual Matches
- Open My mutual matches to see your matches and match statistics.
- Search your matches, view a match's profile or play games together.

8.7 Games
- Open Games and choose This or That, Compatibility Challenge, Would You Rather or Never Have I Ever.
- Select a user that you matched with and send a game invitation.
- Complete the game and view the results or previous sessions through Game History.

8.8 Messages
- Open Messages and select a conversation with one of your matches.
- Type a message and click Send or press Enter. Use the emoji picker to add emojis.
- View message history, conversation previews and unread message counts.

8.9 Moments (Feed)
- Open Moments to browse the social feed.
- Create a text or photo post and post it.
- Like or unlike posts, add comments and reply to comments.
- Delete your own posts and comments or report inappropriate posts when necessary.

8.10 Notifications
- Open Notifications to view likes, matches, unsuccessful matches, messages, comments, replies, game invitations, game completion, profile updates and password changes.
- Filter notifications using All, Unread, Matches or Messages.

8.11 Cupid Chatbot
- Click Ask Cupid.
- Enter a question about dating, relationships, safety or using DateConnect.
- View AI-generated responses and saved conversation history.
- If online AI is unavailable, Cupid provides predefined offline responses.

8.12 Account Settings
- Open Account Settings to change your password or view and unblock blocked users.
- Select Deactivate Account to temporarily deactivate your account. Reactivate account by logging in again.
- Select Delete Account to permanently delete your account.

8.13 Logout
- Click Logout to log out and to return to the login screen.

## Administrator Interface

8.14 Admin
Log in with the administrator account to open the admin dashboard:

- Dashboard: View platform statistics, age and gender distribution, top locations, messaging activity and the profile tree height.
- User Management: Search users by profile ID, name or username, sort the list, view details, ban or unban users and delete accounts.
- Reports: Review pending and reviewed user reports.
- Activity Log: Monitor user and administrator actions.
- Insights: Churn prediction and user groups (choose 2–5 groups), safety and trends statistics.
- DateConnect Assistant: Ask questions about the platform. The assistant can only read data, it cannot change or delete anything.
- Settings: Administrator account settings.

8.15 Logout
- Click Log out to return to the login screen.

9. Repository Contents

- Source code – DateConnect/
- Unit tests – DateConnect.Tests/
- SQL scripts – Database/
- Report (PDF) – Report/
- Video demonstration – Video/
- Minutes of meetings – Meeting_Minutes/
- Sprints – Sprints/


