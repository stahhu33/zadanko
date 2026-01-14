using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace dodajPracownika
{
    public partial class Form1 : Form
    {
        /*******************************************************************************
        nazwa funkcji: Form1 (konstruktor)
        parametry wejściowe: brak
        wartość zwracana: brak
        informacje: Inicjalizuje komponenty formularza.
        autor: Stanisław Kuźniar
        *******************************************************************************/
        public Form1()
        {
            InitializeComponent();
        }

        /*******************************************************************************
        nazwa funkcji: button1_Click
        parametry wejściowe:
            object sender – obiekt wywołujący zdarzenie
            EventArgs e – argumenty zdarzenia
        wartość zwracana: brak
        informacje:
            Obsługuje kliknięcie przycisku generowania hasła.
            Sprawdza poprawność długości hasła oraz zaznaczone typy znaków,
            a następnie generuje losowe hasło.
        autor: Stanisław Kuźniar
        *******************************************************************************/
        private void button1_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(textBoxHaslo.Text, out int length) || textBoxHaslo.TextLength <= 0)
            {
                MessageBox.Show("Podaj poprawną długość hasła: ");
                return;
            }

            string charset = "";

            if (checkMaleLitery.Checked)
            {
                charset += "abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ";
            }
            if (checkCyfry.Checked)
            {
                charset += "0123456789";
            }
            if (checkZnakiSpecjalne.Checked)
            {
                charset += "!@#$%^&*()_+-=";
            }

            if (string.IsNullOrEmpty(charset))
            {
                MessageBox.Show("Zaznacz przynajmniej jeden typ znaków.");
                return;
            }

            string password = GeneratePassword(length, charset);
            textHaslo.Text = password;
            MessageBox.Show($"Wygenerowane hasło:\n{password}", "Hasło");
        }

        /*******************************************************************************
        nazwa funkcji: GeneratePassword
        parametry wejściowe:
            int length – długość generowanego hasła
            string charset – zbiór znaków użytych do generowania hasła
        wartość zwracana:
            string – wygenerowane hasło
        informacje:
            Generuje losowe hasło o zadanej długości z podanego zestawu znaków.
        autor: Stanisław Kuźniar
        *******************************************************************************/
        private string GeneratePassword(int length, string charset)
        {
            StringBuilder sb = new StringBuilder();
            Random rnd = new Random();

            for (int i = 0; i < length; i++)
            {
                int index = rnd.Next(charset.Length);
                sb.Append(charset[index]);
            }

            return sb.ToString();
        }

        /*******************************************************************************
        nazwa funkcji: button2_Click
        parametry wejściowe:
            object sender – obiekt wywołujący zdarzenie
            EventArgs e – argumenty zdarzenia
        wartość zwracana: brak
        informacje:
            Obsługuje kliknięcie przycisku zapisu danych pracownika.
            Sprawdza poprawność danych i wyświetla podsumowanie.
        autor: Stanisław Kuźniar
        *******************************************************************************/
        private void button2_Click(object sender, EventArgs e)
        {
            string imie = textBoxImie.Text;
            string nazwisko = textBoxNazwisko.Text;
            string stanowisko = comboBox1.Text;
            string haslo = textHaslo.Text;

            if (string.IsNullOrEmpty(imie) || string.IsNullOrEmpty(nazwisko))
            {
                MessageBox.Show("Uzupełnij imię i nazwisko!");
                return;
            }

            if (string.IsNullOrEmpty(haslo))
            {
                MessageBox.Show("Najpierw wygeneruj hasło!");
                return;
            }

            string info = $"Hasło: {haslo}\nImię: {imie}\nNazwisko: {nazwisko}\nStanowisko: {stanowisko}";
            MessageBox.Show(info, "Dane pracownika");
        }
    }
}
