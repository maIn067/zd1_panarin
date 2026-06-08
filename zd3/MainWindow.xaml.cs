using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace zd3
{
    /// <summary>
    /// Логика взаимодействия для MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        private Playlist myplst; //экземпляр плейлиста
        public MainWindow()
        {
            InitializeComponent();
            myplst = new Playlist(); //создается новый плейлист
            UpdateUI();

        }
        //обновление списка песен
        private void UpdateUI()
        {
            List_Songs.Items.Clear();
            foreach (string song in myplst.AllSongs())
            {
                List_Songs.Items.Add(song);
            }
            Current_Song.Text = myplst.GetCurrSngInf();
        }
        //добавить песню
        private void AddSong_Click(object sender, RoutedEventArgs e)
        {
            string author = txtAuthor.Text.Trim();
            string title = txtName.Text.Trim();
            string filename = txtFile.Text.Trim();

            if (string.IsNullOrWhiteSpace(author))
            {
                MessageBox.Show("Введите автора");
                return;
            }
            if (string.IsNullOrWhiteSpace(title))
            {
                MessageBox.Show("Введите название");
                return;
            }
            if (string.IsNullOrWhiteSpace(filename))
            {
                MessageBox.Show("Введите имя файла");
                return;
            }
            myplst.AddSong(author, title, filename);
            UpdateUI();
            txtAuthor.Text = "";
            txtName.Text = "";
            txtFile.Text = "";
        }
        //удалить песню
        private void RemoveSong_click(object sender, RoutedEventArgs e)
        {
            if (List_Songs.SelectedIndex == -1)
            {
                MessageBox.Show("Выберите песню для удаления");
                return;
            }
            myplst.RemoveSong(List_Songs.SelectedIndex);
            UpdateUI();
        }
        //след.песня
        private void NextSong_click(object sender, RoutedEventArgs e)
        {
            myplst.NextSng();
            UpdateUI();
        }
        //предыдущ. песня
        private void BAckSong_click(object sender, RoutedEventArgs e)
        {
            myplst.BackSng();
            UpdateUI();
        }
        //в начало списка песен
        private void ToStartOfList(object sender, RoutedEventArgs e)
        {
            myplst.GoToStrt();
            UpdateUI();
        }
        //найти по индексу
        private void FoundToIndex(object sender, RoutedEventArgs e)
        {
            GoToIndex_Click(sender, e);
        }
        private void GoToIndex_Click(object sender, RoutedEventArgs e)
        {
            if (int.TryParse(TxtIndex.Text, out int index))
            {
                myplst.GoToIndex(index);
                UpdateUI();
            }
            else
            {
                MessageBox.Show("Введите число");
            }
        }
        //очистить плейлист
        private void ClearPlaylistt_click(object sender, RoutedEventArgs e)
        {
            myplst.ClearPlaylist();
            UpdateUI();
        }
        private void Exit_click(object sender, RoutedEventArgs e)
        {
            Application.Current.Shutdown();
        }
        private void MenuItem_Click(object sender, RoutedEventArgs e)
        {

        }

    }
}
