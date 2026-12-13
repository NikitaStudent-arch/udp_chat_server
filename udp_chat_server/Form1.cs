using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace udp_chat_server
{
    public partial class Form1 : Form
    {
        private const int port = 5000;
        UdpClient listener;

        public Form1()
        {
            InitializeComponent();
            listener = new UdpClient(port);
        }

        private void StartListener()
        {
            tb_print_message.Invoke((MethodInvoker)(() => tb_print_message.Text += $"Порт прослуховування: {port}\n"));
            try
            {
                IPEndPoint remoteEP = new IPEndPoint(IPAddress.Any, 0);

                byte[] message_size = listener.Receive(ref remoteEP);
                tb_print_message.Invoke((MethodInvoker)(() => tb_print_message.Text += "Клієнт підключився ...\n"));
                int size = BitConverter.ToInt32(message_size, 0);

                byte[] message_bytes = new byte[size];
                int offset = 0;
                while (offset < size)
                {
                    byte[] chunk = listener.Receive(ref remoteEP);
                    Array.Copy(chunk, 0, message_bytes, offset, chunk.Length);
                    offset += chunk.Length;
                }

                string message = Encoding.UTF8.GetString(message_bytes);
                tb_print_message.Invoke((MethodInvoker)(() => tb_print_message.Text += $"Клієнт: {message}\n"));

                byte[] size_header = listener.Receive(ref remoteEP);
                long file_size = BitConverter.ToInt64(size_header, 0);

                FileStream fileStream = new FileStream(
                    "photo.jpg", FileMode.Create, FileAccess.Write
                );
                long total_read = 0;
                while (total_read < file_size)
                {
                    byte[] buffer = listener.Receive(ref remoteEP);
                    fileStream.Write(buffer, 0, buffer.Length);
                    total_read += buffer.Length;
                }

                fileStream.Close();
                Image image = Image.FromFile("photo.jpg");
                listener.Close();

                tb_print_message.Invoke((MethodInvoker)(() => tb_print_message.Text += "Фото отримано!\n"));
            }
            catch (Exception ex)
            {
                tb_print_message.Invoke((MethodInvoker)(() => tb_print_message.Text += $"{ex.Message}\n"));
            }
        }

        private void btn_get_picture_Click(object sender, EventArgs e)
        {
            new System.Threading.Thread(() =>
            {
                StartListener();
            }).Start();
        }
    }
}
