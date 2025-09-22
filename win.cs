using System;
using System.Drawing;  
using System.Windows.Forms;

public class HelloForm
{
    public static int Main()
    {
        // створюємо форму
        Form fm = new Form();
        fm.Text = "Форма з кнопкою";
        fm.Width = 300;
        fm.Height = 200;

        // створюємо кнопку
        Button btn = new Button();
        btn.Text = "Click";
        btn.Left = 100;
        btn.Top = 70;
        btn.Width = 100;

        // обробник натискання
        btn.Click += (sender, e) =>
        {
            MessageBox.Show("Hello!");
        };

        // зміна кольору при наведенні
        btn.MouseEnter += (sender, e) =>
        {
            btn.BackColor = Color.LightGreen;
        };

        // повертаємо колір назад при виході
        btn.MouseLeave += (sender, e) =>
        {
            btn.BackColor = SystemColors.Control;
        };

        // додаємо кнопку на форму
        fm.Controls.Add(btn);

        // показуємо форму
        fm.ShowDialog();

        return 0;
    }
}
