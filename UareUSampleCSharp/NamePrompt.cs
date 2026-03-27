using System;
using System.Windows.Forms;

namespace UareUSampleCSharp
{
    // Simple input dialog to get a name from the user.
    public static class NamePrompt
    {
        public static string ShowDialog(string text, string caption)
        {
            using (Form prompt = new Form())
            {
                prompt.Width = 400;
                prompt.Height = 150;
                prompt.FormBorderStyle = FormBorderStyle.FixedDialog;
                prompt.Text = caption;
                prompt.StartPosition = FormStartPosition.CenterParent;

                Label textLabel = new Label() { Left = 10, Top = 10, Width = 360, Text = text };
                TextBox inputBox = new TextBox() { Left = 10, Top = 35, Width = 360 };
                Button confirmation = new Button() { Text = "OK", Left = 210, Width = 75, Top = 65, DialogResult = DialogResult.OK };
                Button cancel = new Button() { Text = "Cancel", Left = 295, Width = 75, Top = 65, DialogResult = DialogResult.Cancel };

                confirmation.Click += (sender, e) => { prompt.Close(); };
                cancel.Click += (sender, e) => { inputBox.Text = null; prompt.Close(); };

                prompt.Controls.Add(textLabel);
                prompt.Controls.Add(inputBox);
                prompt.Controls.Add(confirmation);
                prompt.Controls.Add(cancel);
                prompt.AcceptButton = confirmation;
                prompt.CancelButton = cancel;

                var result = prompt.ShowDialog();
                if (result == DialogResult.OK)
                {
                    return inputBox.Text;
                }
                return null;
            }
        }
    }
}
