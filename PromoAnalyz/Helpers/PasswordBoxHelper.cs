    using System.Windows;
    using System.Windows.Controls;

    namespace PromoAnalyz.Helpers
    {
        public static class PasswordBoxHelper
        {
            public static string Password { get; set; } = string.Empty;

            public static readonly DependencyProperty BindPasswordProperty =
                DependencyProperty.RegisterAttached(
                    "BindPassword",
                    typeof(bool),
                    typeof(PasswordBoxHelper),
                    new PropertyMetadata(false, OnBindPasswordChanged));

            public static void SetBindPassword(DependencyObject obj, bool value)
                => obj.SetValue(BindPasswordProperty, value);

            public static bool GetBindPassword(DependencyObject obj)
                => (bool)obj.GetValue(BindPasswordProperty);

            private static void OnBindPasswordChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
            {
                if (!(d is PasswordBox box)) return;

                if ((bool)e.NewValue)
                    box.PasswordChanged += OnPasswordChanged;
                else
                    box.PasswordChanged -= OnPasswordChanged;
            }

            private static void OnPasswordChanged(object sender, RoutedEventArgs e)
            {
                if (sender is PasswordBox box)
                    Password = box.Password;
            }
        }
    }