using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Xml.Linq;

namespace zd3
{
    class Playlist
    {
        private List<Song> list;
        private int currentIndex;

        public Playlist()
        {
            list = new List<Song>();
            currentIndex = 0;
        }

        public Song CurrentSong()
        {
            if (list.Count > 0)
                return list[currentIndex];
            else
                throw new IndexOutOfRangeException(
                    "Невозможно получить текущую аудиозапись для пустого плейлиста!");
        }

        //метод для получения кол-ва песен
        public int GetCountOfSong()
        {
            return list.Count;
        }

        //1 добавление по частям
        public void AddSong(string author, string name,string filename)
        {
            if (string.IsNullOrEmpty(author))
            {
                MessageBox.Show("Автор обязательно должен быть", "Ошибка");
                return;
            }
            if (string.IsNullOrEmpty(name))
            {
                MessageBox.Show("Песен без названия не может быть", "Ошибка");
                return;
            }
            if (string.IsNullOrEmpty(filename))
            {
                MessageBox.Show("у файла обязательно должно быть имя", "Ошибка");
                return;
            }
            for (int i = 0; i < list.Count; i++)
            {
                if (list[i].Author == author && list[i].Title == name && list[i].Filename == filename)
                {
                    MessageBox.Show("Такая песня уже есть в плейлисте");
                    return;
                }
            }
            Song newSong = new Song();
            newSong.Author = author;
            newSong.Title = name;
            newSong.Filename = filename;
            list.Add(newSong);
        }

        //2 перегрузка добавление структурой song
        public void AddSong(Song song)
        {
            if (string.IsNullOrEmpty(song.Author))
            {
                MessageBox.Show("Автор обязательно должен быть", "Ошибка");
                return;
            }
            if (string.IsNullOrEmpty(song.Title))
            {
                MessageBox.Show("Песен без названия не может быть", "Ошибка");
                return;
            }
            if (string.IsNullOrEmpty(song.Filename))
            {
                MessageBox.Show("у файла обязательно должно быть имя", "Ошибка");
                return;
            }
            for (int i = 0; i < list.Count; i++)
            {
                if (list[i].Author == song.Author && list[i].Title == song.Title && list[i].Filename == song.Filename)
                {
                    MessageBox.Show("Такая песня уже есть в плейлисте");
                    return;
                }
            }
            list.Add(song);
        }

        //следующая песня
        public void NextSng()
        {
            if (list.Count == 0)
            {
                MessageBox.Show("Ваш плейлист пустой");
                return;
            }
            if (currentIndex + 1 < list.Count)
            {
                currentIndex++;
            }
            else
            {
                MessageBox.Show("Вы дошли до конца своего плейлиста");
            }

        }

        //предыдущая песня
        public void BackSng()
        {
            if (list.Count == 0)
            {
                MessageBox.Show("Ваш плейлист пустой");
                return;
            }
            if (currentIndex - 1 >= 0)
            {
                currentIndex--;
            }
            else
            {
                MessageBox.Show("это первая песня в плейлисте");
            }
        }

        //переход к песне по индексу
        public void GoToIndex(int index)
        {
            if (list.Count == 0)
            {
                MessageBox.Show("Ваш плейлист пустой");
                return;
            }
            if (index < 0 || index >= list.Count)
            {
                MessageBox.Show($"Индекс ваших треков должен быть от 0 до {list.Count - 1}");
                return;
            }
            currentIndex = index;
        }

        //переход к началу списка
        public void GoToStrt()
        {
            if (list.Count == 0)
            {
                MessageBox.Show("Ваш плейлист пустой");
                return;
            }
            currentIndex = 0;
        }

        //1 удаление по индексу
        public void RemoveSong(int index)
        {
            if (list.Count == 0)
            {
                MessageBox.Show("Ваш плейлист пустой");
                return;
            }
            if (index < 0 || index >= list.Count)
            {
                MessageBox.Show($"Индекс ваших треков должен быть от 0 до {list.Count - 1}");
                return;
            }
            list.RemoveAt(index);
            if (currentIndex == 0)
            {
                currentIndex = 0;
            }
            else if (currentIndex >= list.Count)
            {
                currentIndex = list.Count - 1;
            }
        }

        //2 перегрузка удаление по значению song (по первому совпадению)
        public void RemoveSong(Song song)
        {
            if (list.Count == 0)
            {
                MessageBox.Show("Ваш плейлист пустой");
                return;
            }
            int index = -1;
            for (int i = 0; i < list.Count; i++)
            {
                if (list[i].Author == song.Author && list[i].Title == song.Title && list[i].Filename == song.Filename)
                {
                    index = i;
                    break;
                }
            }
            if (index == -1)
            {
                MessageBox.Show("Песня не найдена");
            }
            RemoveSong(index);
        }

        //очистить плейлист
        public void ClearPlaylist()
        {
            if (list.Count == 0)
            {
                MessageBox.Show("Ваш плейлист пустой");
                return;
            }
            list.Clear();
            currentIndex = 0;
        }

        //получение списка для показа
        public List<string> AllSongs()
        {
            List<string> result = new List<string>();
            if (list.Count == 0)
            {
                result.Add("Плейлист пуст");
            }
            for (int i = 0; i < list.Count; i++)
            {
                result.Add($"{i}. {list[i].Author} - {list[i].Title}");
            }
            return result;
        }

        //инфа о текущей песне
        public string GetCurrSngInf()
        {
            if (list.Count == 0)
            {
                return "нет текущей песни (плейлист пуст)";
            }
            Song current = list[currentIndex];
            return $"текущая песня: {current.Author} - {current.Title} [{current.Filename}]";
        }
    }
}
