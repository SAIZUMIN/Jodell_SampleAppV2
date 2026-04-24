using System.Collections.ObjectModel;

namespace SampleAppV2;

// ═══════════════════════════════════════════════════════════════
//  DATA MODELS
// ═══════════════════════════════════════════════════════════════

public class Story
{
    public string Username { get; set; } = string.Empty;
    public string AvatarImage { get; set; } = string.Empty;
    public string AvatarColor { get; set; } = "#E8E8E8";
    public bool IsOwn { get; set; } = false;
}

public class PostComment
{
    public string Author { get; set; } = string.Empty;
    public string AvatarEmoji { get; set; } = "👤";
    public string AvatarColor { get; set; } = "#E8E8E8";
    public string Text { get; set; } = string.Empty;
    public string TimeAgo { get; set; } = string.Empty;
}

public class SocialFeed : System.ComponentModel.INotifyPropertyChanged
{
    private bool _isLiked;
    private int _likeCount;
    private string _caption = string.Empty;

    public int DbId { get; set; } = 0;
    public string Author { get; set; } = string.Empty;
    public string AvatarEmoji { get; set; } = "👤";
    public string AvatarColor { get; set; } = "#E8E8E8";
    public string PublishedDateTime { get; set; } = string.Empty;

    public string Caption
    {
        get => _caption;
        set { _caption = value; OnPropertyChanged(); }
    }

    public string PostEmoji { get; set; } = "🖼️";
    public string PostColor { get; set; } = "#F0F0F0";
    public bool IsPublic { get; set; } = true;
    public string PrivacyLabel => IsPublic ? "🌍 Public" : "🔒 Private";

    public bool IsLiked
    {
        get => _isLiked;
        set { _isLiked = value; OnPropertyChanged(); OnPropertyChanged(nameof(LikeIcon)); }
    }

    public int LikeCount
    {
        get => _likeCount;
        set { _likeCount = value; OnPropertyChanged(); }
    }

    public string LikeIcon => IsLiked ? "❤️" : "🤍";

    public ObservableCollection<PostComment> Comments { get; set; } = new();
    public int CommentCount => Comments.Count;
    public string ViewCommentsText => Comments.Count == 0
        ? "Be the first to comment"
        : $"View all {Comments.Count} comments";

    public void RefreshCommentBindings()
    {
        OnPropertyChanged(nameof(CommentCount));
        OnPropertyChanged(nameof(ViewCommentsText));
    }

    public event System.ComponentModel.PropertyChangedEventHandler? PropertyChanged;
    protected void OnPropertyChanged([System.Runtime.CompilerServices.CallerMemberName] string? n = null)
        => PropertyChanged?.Invoke(this, new System.ComponentModel.PropertyChangedEventArgs(n));
}

// ═══════════════════════════════════════════════════════════════
//  PAGE CODE-BEHIND
// ═══════════════════════════════════════════════════════════════

public partial class SocialFeedPage : ContentPage
{
    public ObservableCollection<SocialFeed> Posts { get; set; } = new();
    public ObservableCollection<Story> Stories { get; set; } = new();

    private readonly DatabaseService _db = new();

    public SocialFeedPage()
    {
        InitializeComponent();
        BindingContext = this;
        LoadStories();

        // ADD THIS LINE
        System.Diagnostics.Debug.WriteLine($">>> DB PATH: {Path.Combine(FileSystem.AppDataDirectory, "instajodes.db3")}");
    }
    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await LoadPostsFromDatabaseAsync();
    }

    // ═══════════════════════════════════════════════════════════
    //  STORIES
    // ═══════════════════════════════════════════════════════════

    private void LoadStories()
    {
        Stories.Clear();
        Stories.Add(new Story { Username = "Prof Jodes", AvatarImage = "prof.png", AvatarColor = "#E8F4FD", IsOwn = true });
        Stories.Add(new Story { Username = "HallOfFame", AvatarImage = "hall.png", AvatarColor = "#FFF3E0" });
        Stories.Add(new Story { Username = "Jodes", AvatarImage = "jodes.jpg", AvatarColor = "#F3E5F5" });
        Stories.Add(new Story { Username = "JodesMultiverse", AvatarImage = "jodesss.png", AvatarColor = "#E8F5E9" });
        Stories.Add(new Story { Username = "Copy", AvatarImage = "ebargs.JPG", AvatarColor = "#FFF8E1" });
        Stories.Add(new Story { Username = "Wanaku kabalo", AvatarImage = "jodell.JPG", AvatarColor = "#E3F2FD" });
    }

    // ═══════════════════════════════════════════════════════════
    //  LOAD POSTS FROM SQLITE
    // ═══════════════════════════════════════════════════════════

    private async Task LoadPostsFromDatabaseAsync()
    {
        var records = await _db.GetAllPostsAsync();
        Posts.Clear();
        foreach (var r in records)
            Posts.Add(MapRecordToFeed(r));

        if (Posts.Count == 0)
            await SeedSamplePostsAsync();
    }

    private static SocialFeed MapRecordToFeed(PostRecord r) => new()
    {
        DbId = r.Id,
        Author = r.Author,
        AvatarEmoji = r.AvatarEmoji,
        AvatarColor = r.AvatarColor,
        Caption = r.Caption,
        PublishedDateTime = r.PublishedDateTime,
        PostEmoji = r.PostEmoji,
        PostColor = r.PostColor,
        IsPublic = r.IsPublic,
        LikeCount = r.LikeCount
    };

    private async Task SeedSamplePostsAsync()
    {
        var samples = new List<PostRecord>
        {
            new() { Author="andrei_dev",   AvatarEmoji="😎", AvatarColor="#FFF3E0", Caption="Just shipped the new feature! 🚀 Six months of hard work finally live. #buildinpublic #dotnet #maui", PublishedDateTime="30 minutes ago", PostEmoji="🚀", PostColor="#E8EAF6", IsPublic=true,  LikeCount=248  },
            new() { Author="maria_art",    AvatarEmoji="🎨", AvatarColor="#E8F5E9", Caption="Golden hour in Cebu never disappoints 🌅 Sometimes you just need to stop and appreciate the beauty.",   PublishedDateTime="2 hours ago",    PostEmoji="🌅", PostColor="#FFF8E1", IsPublic=true,  LikeCount=512  },
            new() { Author="kurt.codes",   AvatarEmoji="🧑‍💻",AvatarColor="#F3E5F5", Caption="Late night coding session hit different ☕🖥️ Building something cool — stay tuned. #developer",      PublishedDateTime="5 hours ago",    PostEmoji="☕", PostColor="#EFEBE9", IsPublic=true,  LikeCount=97   },
            new() { Author="sofia.travel", AvatarEmoji="✈️", AvatarColor="#E3F2FD", Caption="Exploring hidden gems across Southeast Asia 🌏 Every alley tells a story. Every meal is an adventure.",PublishedDateTime="1 day ago",      PostEmoji="🌏", PostColor="#E3F2FD", IsPublic=false, LikeCount=1203 },
            new() { Author="jakethepho",   AvatarEmoji="📸", AvatarColor="#FFF8E1", Caption="New lens, new perspective 📷✨ Photography isn't just about capturing moments — it's about creating them.",PublishedDateTime="2 days ago",   PostEmoji="📷", PostColor="#F3E5F5", IsPublic=true,  LikeCount=334  },
        };
        foreach (var s in samples)
            await _db.SavePostAsync(s);
        await LoadPostsFromDatabaseAsync();
    }

    // ═══════════════════════════════════════════════════════════
    //  NAV BAR
    // ═══════════════════════════════════════════════════════════

    private async void OnNotificationTapped(object sender, EventArgs e)
    {
        var records = await _db.GetAllPostsAsync();
        await DisplayAlert(
            "SQLite Check",
            $"Total posts in database: {records.Count}\n\n" +
            string.Join("\n", records.Select(r => $"• {r.Author}: {r.Caption[..Math.Min(30, r.Caption.Length)]}...")),
            "OK");
    }

    private async void OnCreatePostTapped(object sender, EventArgs e)
        => await ShowCreatePostModal();

    // ═══════════════════════════════════════════════════════════
    //  STORY HANDLER
    // ═══════════════════════════════════════════════════════════

    private async void OnStoryTapped(object sender, TappedEventArgs e)
    {
        if (e.Parameter is not Story story) return;
        if (story.IsOwn) { await DisplayAlert("Your Story", "Create your first story!", "OK"); return; }
        await DisplayAlert(story.Username, $"Viewing {story.Username}'s story 📖", "Close");
    }

    // ═══════════════════════════════════════════════════════════
    //  POST HANDLERS
    // ═══════════════════════════════════════════════════════════

    private async void OnLikeTapped(object sender, TappedEventArgs e)
    {
        if (e.Parameter is not SocialFeed post) return;
        post.IsLiked = !post.IsLiked;
        post.LikeCount += post.IsLiked ? 1 : -1;
        if (sender is Label lbl)
        {
            await lbl.ScaleTo(1.4, 100, Easing.CubicOut);
            await lbl.ScaleTo(1.0, 100, Easing.CubicIn);
        }
    }

    private async void OnPostImageTapped(object sender, TappedEventArgs e)
    {
        if (e.Parameter is not SocialFeed post) return;
        await Navigation.PushModalAsync(BuildPostDetailPage(post), animated: true);
    }

    // ═══════════════════════════════════════════════════════════
    //  MODAL — POST DETAIL
    // ═══════════════════════════════════════════════════════════

    private ContentPage BuildPostDetailPage(SocialFeed post)
    {
        var commentListStack = new StackLayout { Spacing = 12, Padding = new Thickness(0, 8) };
        RefreshCommentList(commentListStack, post);

        var commentEntry = new Entry
        {
            Placeholder = "Add a comment...",
            PlaceholderColor = Color.FromArgb("#8E8E8E"),
            TextColor = Color.FromArgb("#262626"),
            BackgroundColor = Colors.Transparent,
            ReturnType = ReturnType.Send,
            HorizontalOptions = LayoutOptions.Fill
        };

        var sendBtn = new Border
        {
            BackgroundColor = Color.FromArgb("#0095F6"),
            StrokeShape = new Microsoft.Maui.Controls.Shapes.RoundRectangle { CornerRadius = new CornerRadius(16) },
            Stroke = Colors.Transparent,
            Padding = new Thickness(12, 6),
            Content = new Label { Text = "Post", TextColor = Colors.White, FontAttributes = FontAttributes.Bold, FontSize = 13 }
        };

        void DoPostComment()
        {
            if (string.IsNullOrWhiteSpace(commentEntry.Text)) return;
            post.Comments.Add(new PostComment { Author = "you", AvatarEmoji = "🙂", AvatarColor = "#E8F4FD", Text = commentEntry.Text.Trim(), TimeAgo = "Just now" });
            commentEntry.Text = string.Empty;
            RefreshCommentList(commentListStack, post);
            post.RefreshCommentBindings();
        }

        commentEntry.Completed += (_, _) => DoPostComment();
        sendBtn.GestureRecognizers.Add(new TapGestureRecognizer { Command = new Command(DoPostComment) });

        var likeIcon = new Label { Text = post.LikeIcon, FontSize = 28 };
        var likeCnt = new Label { Text = $"{post.LikeCount} likes", FontAttributes = FontAttributes.Bold, TextColor = Color.FromArgb("#262626"), FontSize = 14 };

        likeIcon.GestureRecognizers.Add(new TapGestureRecognizer
        {
            Command = new Command(async () =>
            {
                post.IsLiked = !post.IsLiked;
                post.LikeCount += post.IsLiked ? 1 : -1;
                likeIcon.Text = post.LikeIcon;
                likeCnt.Text = $"{post.LikeCount} likes";
                await likeIcon.ScaleTo(1.4, 100, Easing.CubicOut);
                await likeIcon.ScaleTo(1.0, 100, Easing.CubicIn);
            })
        });

        var closeX = new Label { Text = "✕", FontSize = 20, TextColor = Color.FromArgb("#262626"), HorizontalOptions = LayoutOptions.End, Padding = new Thickness(8, 0, 0, 0) };
        closeX.GestureRecognizers.Add(new TapGestureRecognizer { Command = new Command(async () => await Navigation.PopModalAsync(true)) });

        var hdr = new Grid { ColumnDefinitions = { new(GridLength.Auto), new(GridLength.Star), new(GridLength.Auto) }, Padding = new Thickness(12, 10), ColumnSpacing = 10 };
        var av = new Border { StrokeShape = new Microsoft.Maui.Controls.Shapes.Ellipse(), StrokeThickness = 0, WidthRequest = 40, HeightRequest = 40, Content = new Label { Text = post.AvatarEmoji, FontSize = 22, HorizontalOptions = LayoutOptions.Center, VerticalOptions = LayoutOptions.Center, BackgroundColor = Color.FromArgb(post.AvatarColor) } };
        var as2 = new StackLayout { Spacing = 0, VerticalOptions = LayoutOptions.Center, Children = { new Label { Text = post.Author, FontAttributes = FontAttributes.Bold, FontSize = 14, TextColor = Color.FromArgb("#262626") }, new Label { Text = post.PublishedDateTime, FontSize = 12, TextColor = Color.FromArgb("#8E8E8E") } } };
        Grid.SetColumn(av, 0); Grid.SetColumn(as2, 1); Grid.SetColumn(closeX, 2);
        hdr.Children.Add(av); hdr.Children.Add(as2); hdr.Children.Add(closeX);

        var img = new Border { BackgroundColor = Color.FromArgb(post.PostColor), HeightRequest = 280, StrokeThickness = 0, Content = new Label { Text = post.PostEmoji, FontSize = 90, HorizontalOptions = LayoutOptions.Center, VerticalOptions = LayoutOptions.Center } };

        var actions = new StackLayout { Orientation = StackOrientation.Horizontal, Padding = new Thickness(12, 8), Spacing = 16, Children = { likeIcon, new Label { Text = "💬", FontSize = 24, VerticalOptions = LayoutOptions.Center } } };

        var caption = new StackLayout
        {
            Padding = new Thickness(12, 0, 12, 12),
            Spacing = 4,
            Children = { likeCnt, new Label { FormattedText = new FormattedString { Spans = { new Span { Text = post.Author, FontAttributes = FontAttributes.Bold, TextColor = Color.FromArgb("#262626") }, new Span { Text = " " }, new Span { Text = post.Caption, TextColor = Color.FromArgb("#262626") } } }, FontSize = 14 } }
        };

        var scroll = new ScrollView
        {
            Content = new StackLayout { Spacing = 0, Children = { hdr, img, actions, caption, new BoxView { Color = Color.FromArgb("#EFEFEF"), HeightRequest = 1 }, new Label { Text = "Comments", FontAttributes = FontAttributes.Bold, FontSize = 15, TextColor = Color.FromArgb("#262626"), Padding = new Thickness(12, 10, 12, 0) }, new StackLayout { Padding = new Thickness(12, 0), Children = { commentListStack } } } }
        };

        var inputBar = new Border
        {
            BackgroundColor = Color.FromArgb("#FAFAFA"),
            Stroke = Color.FromArgb("#EFEFEF"),
            StrokeThickness = 1,
            Padding = new Thickness(12, 8),
            Content = new Grid { ColumnDefinitions = { new(GridLength.Star), new(GridLength.Auto) }, ColumnSpacing = 8, Children = { commentEntry, sendBtn } }
        };
        Grid.SetColumn(sendBtn, 1);

        var outer = new Grid { RowDefinitions = { new(GridLength.Star), new(GridLength.Auto) }, Children = { scroll, inputBar } };
        Grid.SetRow(inputBar, 1);

        return new ContentPage { BackgroundColor = Colors.White, Content = outer };
    }

    private void RefreshCommentList(StackLayout container, SocialFeed post)
    {
        container.Children.Clear();
        if (post.Comments.Count == 0)
        {
            container.Children.Add(new Label { Text = "No comments yet. Be the first!", TextColor = Color.FromArgb("#8E8E8E"), FontSize = 13, HorizontalOptions = LayoutOptions.Center, Margin = new Thickness(0, 16) });
            return;
        }
        foreach (var c in post.Comments)
        {
            var row = new Grid { ColumnDefinitions = { new(GridLength.Auto), new(GridLength.Star) }, ColumnSpacing = 10, Margin = new Thickness(0, 0, 0, 4) };
            var av = new Border { StrokeShape = new Microsoft.Maui.Controls.Shapes.Ellipse(), StrokeThickness = 0, WidthRequest = 32, HeightRequest = 32, VerticalOptions = LayoutOptions.Start, Content = new Label { Text = c.AvatarEmoji, FontSize = 16, HorizontalOptions = LayoutOptions.Center, VerticalOptions = LayoutOptions.Center, BackgroundColor = Color.FromArgb(c.AvatarColor) } };
            var tx = new StackLayout { Spacing = 2, Children = { new Label { FormattedText = new FormattedString { Spans = { new Span { Text = c.Author, FontAttributes = FontAttributes.Bold, TextColor = Color.FromArgb("#262626"), FontSize = 13 }, new Span { Text = " " }, new Span { Text = c.Text, TextColor = Color.FromArgb("#262626"), FontSize = 13 } } } }, new Label { Text = c.TimeAgo, FontSize = 11, TextColor = Color.FromArgb("#8E8E8E") } } };
            Grid.SetColumn(av, 0); Grid.SetColumn(tx, 1);
            row.Children.Add(av); row.Children.Add(tx);
            container.Children.Add(row);
        }
    }

    // ═══════════════════════════════════════════════════════════
    //  MODAL — CREATE POST  (SQLite save)
    // ═══════════════════════════════════════════════════════════

    private async Task ShowCreatePostModal()
    {
        var emojiOptions = new[] { ("🌅", "#FFF8E1"), ("🚀", "#E8EAF6"), ("🎨", "#F3E5F5"), ("☕", "#EFEBE9"), ("📸", "#FFF3E0"), ("🌏", "#E3F2FD"), ("🎉", "#E8F5E9"), ("💡", "#FFFDE7") };
        string selectedEmoji = emojiOptions[0].Item1;
        string selectedColor = emojiOptions[0].Item2;
        Border? activeFrame = null;

        // Emoji row
        var emojiStack = new HorizontalStackLayout { Spacing = 8 };
        foreach (var (emoji, color) in emojiOptions)
        {
            var le = emoji; var lc = color;
            var fr = new Border { BackgroundColor = Color.FromArgb(color), StrokeShape = new Microsoft.Maui.Controls.Shapes.RoundRectangle { CornerRadius = new CornerRadius(8) }, Stroke = Color.FromArgb("#0095F6"), StrokeThickness = 0, Padding = new Thickness(8), Content = new Label { Text = emoji, FontSize = 26 } };
            fr.GestureRecognizers.Add(new TapGestureRecognizer { Command = new Command(() => { selectedEmoji = le; selectedColor = lc; if (activeFrame != null) activeFrame.StrokeThickness = 0; fr.StrokeThickness = 2; activeFrame = fr; }) });
            emojiStack.Children.Add(fr);
        }

        // Author
        var authorEntry = new Entry { Placeholder = "Your name / username...", PlaceholderColor = Color.FromArgb("#8E8E8E"), TextColor = Color.FromArgb("#262626"), BackgroundColor = Color.FromArgb("#FAFAFA"), FontSize = 15 };

        // Caption
        var captionEditor = new Editor { Placeholder = "Write a caption...", PlaceholderColor = Color.FromArgb("#8E8E8E"), TextColor = Color.FromArgb("#262626"), BackgroundColor = Color.FromArgb("#FAFAFA"), HeightRequest = 110, FontSize = 15 };

        // Auto date
        var dateLabel = new Label { Text = $"📅  {DateTime.Now:MMMM dd, yyyy  hh:mm tt}", FontSize = 13, TextColor = Color.FromArgb("#555555"), Padding = new Thickness(4, 8) };

        // Privacy slider
        bool isPublic = true;

        var thumb = new Border
        {
            WidthRequest = 22,
            HeightRequest = 22,
            StrokeShape = new Microsoft.Maui.Controls.Shapes.Ellipse(),
            BackgroundColor = Colors.White,
            Stroke = Colors.Transparent,
            Margin = new Thickness(3, 0, 0, 0),
            HorizontalOptions = LayoutOptions.Start,
            VerticalOptions = LayoutOptions.Center
        };

        var track = new Border
        {
            WidthRequest = 52,
            HeightRequest = 28,
            StrokeShape = new Microsoft.Maui.Controls.Shapes.RoundRectangle { CornerRadius = new CornerRadius(14) },
            BackgroundColor = Color.FromArgb("#0095F6"),
            Stroke = Colors.Transparent,
            HorizontalOptions = LayoutOptions.Start,
            Content = thumb
        };

        var privacyLbl = new Label { Text = "🌍 Public", FontSize = 14, FontAttributes = FontAttributes.Bold, TextColor = Color.FromArgb("#0095F6"), VerticalOptions = LayoutOptions.Center };

        var sliderRow = new StackLayout { Orientation = StackOrientation.Horizontal, Spacing = 12, Children = { track, privacyLbl } };
        sliderRow.GestureRecognizers.Add(new TapGestureRecognizer
        {
            Command = new Command(async () =>
            {
                isPublic = !isPublic;
                await thumb.TranslateTo(isPublic ? 0 : 24, 0, 150, Easing.CubicInOut);
                track.BackgroundColor = isPublic ? Color.FromArgb("#0095F6") : Color.FromArgb("#CCCCCC");
                privacyLbl.Text = isPublic ? "🌍 Public" : "🔒 Private";
                privacyLbl.TextColor = isPublic ? Color.FromArgb("#0095F6") : Color.FromArgb("#888888");
            })
        });

        // Post button
        var page = new ContentPage { BackgroundColor = Colors.White };
        var spinner = new ActivityIndicator { Color = Colors.White, IsRunning = false, IsVisible = false, WidthRequest = 20, HeightRequest = 20 };
        var postBtnLabel = new Label { Text = "Share Post", TextColor = Colors.White, FontAttributes = FontAttributes.Bold, FontSize = 16, HorizontalOptions = LayoutOptions.Center };

        var postBtn = new Border
        {
            BackgroundColor = Color.FromArgb("#0095F6"),
            StrokeShape = new Microsoft.Maui.Controls.Shapes.RoundRectangle { CornerRadius = new CornerRadius(8) },
            Stroke = Colors.Transparent,
            Padding = new Thickness(0, 14),
            HorizontalOptions = LayoutOptions.Fill,
            Content = new StackLayout { Orientation = StackOrientation.Horizontal, Spacing = 8, HorizontalOptions = LayoutOptions.Center, Children = { spinner, postBtnLabel } }
        };

        postBtn.GestureRecognizers.Add(new TapGestureRecognizer
        {
            Command = new Command(async () =>
            {
                if (string.IsNullOrWhiteSpace(authorEntry.Text)) { await page.DisplayAlert("Missing Info", "Please enter your name / username.", "OK"); return; }
                if (string.IsNullOrWhiteSpace(captionEditor.Text)) { await page.DisplayAlert("Missing Info", "Please write a caption.", "OK"); return; }

                spinner.IsVisible = true; spinner.IsRunning = true;
                postBtnLabel.Text = "Saving...";
                postBtn.BackgroundColor = Color.FromArgb("#0077CC");

                var record = new PostRecord
                {
                    Author = authorEntry.Text.Trim(),
                    Caption = captionEditor.Text.Trim(),
                    PublishedDateTime = DateTime.Now.ToString("MMMM dd, yyyy  hh:mm tt"),
                    IsPublic = isPublic,
                    PostEmoji = selectedEmoji,
                    PostColor = selectedColor,
                    AvatarEmoji = "🙂",
                    AvatarColor = "#E8F4FD",
                    LikeCount = 0
                };

                // ── Save to SQLite ──────────────────────────────
                await _db.SavePostAsync(record);

                // ── Prepend to feed instantly ───────────────────
                Posts.Insert(0, MapRecordToFeed(record));

                await Navigation.PopModalAsync(animated: true);
            })
        });

        var cancelBtn = new Border
        {
            Stroke = Color.FromArgb("#DBDBDB"),
            StrokeThickness = 1,
            StrokeShape = new Microsoft.Maui.Controls.Shapes.RoundRectangle { CornerRadius = new CornerRadius(8) },
            Padding = new Thickness(0, 14),
            HorizontalOptions = LayoutOptions.Fill,
            Content = new Label { Text = "Cancel", TextColor = Color.FromArgb("#262626"), FontSize = 16, HorizontalOptions = LayoutOptions.Center }
        };
        cancelBtn.GestureRecognizers.Add(new TapGestureRecognizer { Command = new Command(async () => await Navigation.PopModalAsync(true)) });

        var closeX = new Label { Text = "✕", FontSize = 20, TextColor = Color.FromArgb("#262626"), HorizontalOptions = LayoutOptions.End, VerticalOptions = LayoutOptions.Center, Padding = new Thickness(8, 0, 0, 0) };
        closeX.GestureRecognizers.Add(new TapGestureRecognizer { Command = new Command(async () => await Navigation.PopModalAsync(true)) });

        var topBar = new Grid { ColumnDefinitions = { new(GridLength.Star), new(GridLength.Auto) }, Padding = new Thickness(16, 12), BackgroundColor = Colors.White, Children = { new Label { Text = "New Post", FontAttributes = FontAttributes.Bold, FontSize = 17, TextColor = Color.FromArgb("#262626"), VerticalOptions = LayoutOptions.Center }, closeX } };
        Grid.SetColumn(closeX, 1);

        Border MakeBorder(View content, bool fill = false) => new()
        {
            StrokeShape = new Microsoft.Maui.Controls.Shapes.RoundRectangle { CornerRadius = new CornerRadius(10) },
            Stroke = Color.FromArgb("#DBDBDB"),
            Padding = new Thickness(8, 4),
            BackgroundColor = fill ? Color.FromArgb("#F5F5F5") : Colors.Transparent,
            Content = content
        };

        var scrollContent = new ScrollView
        {
            Content = new StackLayout
            {
                Spacing = 14,
                Padding = new Thickness(16),
                Children =
                {
                    new Label { Text = "Cover Image", FontAttributes = FontAttributes.Bold, FontSize = 14, TextColor = Color.FromArgb("#262626") },
                    new ScrollView { Orientation = ScrollOrientation.Horizontal, Content = emojiStack, HorizontalScrollBarVisibility = ScrollBarVisibility.Never },
                    new Label { Text = "Author",   FontAttributes = FontAttributes.Bold, FontSize = 14, TextColor = Color.FromArgb("#262626") },
                    MakeBorder(authorEntry),
                    new Label { Text = "Caption",  FontAttributes = FontAttributes.Bold, FontSize = 14, TextColor = Color.FromArgb("#262626") },
                    MakeBorder(captionEditor),
                    new Label { Text = "Date (auto-generated)", FontAttributes = FontAttributes.Bold, FontSize = 14, TextColor = Color.FromArgb("#262626") },
                    MakeBorder(dateLabel, fill: true),
                    new Label { Text = "Visibility", FontAttributes = FontAttributes.Bold, FontSize = 14, TextColor = Color.FromArgb("#262626") },
                    new Border { StrokeShape = new Microsoft.Maui.Controls.Shapes.RoundRectangle { CornerRadius = new CornerRadius(10) }, Stroke = Color.FromArgb("#DBDBDB"), Padding = new Thickness(12,10), Content = sliderRow },
                    postBtn,
                    cancelBtn,
                    new BoxView { HeightRequest = 20, Color = Colors.Transparent }
                }
            }
        };

        var outer = new Grid { RowDefinitions = { new(GridLength.Auto), new(GridLength.Star) }, Children = { topBar, scrollContent } };
        Grid.SetRow(scrollContent, 1);
        page.Content = outer;

        await Navigation.PushModalAsync(page, animated: true);
    }
}