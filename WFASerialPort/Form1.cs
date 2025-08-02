using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

using System.IO.Ports;

namespace WFASerialPort
{
    public partial class Form1 : Form
    {
        static SerialPort port;

        private int ledVerde = 0;
        private int ledAmarillo = 0;
        private int ledRojo = 0;

        public Form1()
        {
            InitializeComponent();
            InitPort();
        }

        private void InitPort()
        {

            port = new SerialPort();
            port.PortName = "COM5";       // Cambia esto al puerto correcto
            port.BaudRate = 9600;         // Igual al del Arduino
            port.Parity = Parity.None;
            port.DataBits = 8;
            port.StopBits = StopBits.One;
            port.Handshake = Handshake.None;

            port.DataReceived += (sender, e) =>
            {
                string data = port.ReadLine();
                //Console.WriteLine("Dato recibido: " + data);
                //MessageBox.Show("Dato recibido: " + data);
                ProcessRead(data);
            };

            try
            {
                port.Open();
            }
            catch (Exception ex)
            {
                //Console.WriteLine("Error al abrir el puerto: " + ex.Message);
                MessageBox.Show("Error al abrir el puerto: " + ex.Message);
            }
            //finally

        }

        private void ProcessRead(string data)
        {
            try
            {
                LedInfo ledInfo = Newtonsoft.Json.JsonConvert.DeserializeObject<LedInfo>(data);
                ledVerde = ledInfo.ledV;
                ledAmarillo = ledInfo.ledA;
                ledRojo = ledInfo.ledR;

                if (ledVerde == 1)
                {
                    lblVerde.BackColor = Color.Green;
                }
                else 
                {
                    lblVerde.BackColor = SystemColors.ControlDark;
                }

                if (ledAmarillo == 1)
                {
                    lblAmarillo.BackColor = Color.Yellow;
                }
                else
                {
                    lblAmarillo.BackColor = SystemColors.ControlDark;
                }

                if (ledRojo == 1)
                {
                    lblRojo.BackColor = Color.Red;
                }
                else
                {
                    lblRojo.BackColor = SystemColors.ControlDark;
                }
            }
            catch (Exception ex) {
                
            }
        }


    }
}
