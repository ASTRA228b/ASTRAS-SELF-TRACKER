using BepInEx;
using Photon.Pun;
using System;
using System.IO;
using System.Net;
using System.Net.Http;   
using System.Text;        
using System.Threading.Tasks;
using UnityEngine;


namespace ASTRAS_SELF_TRACKER
{
    [BepInPlugin(INFO.INFO.GUID, INFO.INFO.NAME, INFO.INFO.VERSION)]
    public class MAIN : BaseUnityPlugin
    {
        string NAMES;
        string WEBHOOK;
        bool ROOOM = false;
       
        void Awake()
        {
            PATHS();
        }

        void Update()
        {
            STUFF();
        }

        void PATHS()
        {
            string path = Paths.PluginPath + "\\ASTRAS_SELF_TRACKER";
            string webhookurl = Path.Combine(path, "webhook.txt");
            string NAME = Path.Combine(path, "name.txt");
            WEBHOOK = File.ReadAllText(webhookurl).Trim();
            NAMES = File.ReadAllText(NAME).Trim();
        }

        void STUFF()
        {
            bool inroom = PhotonNetwork.InRoom;
            int players = PhotonNetwork.CurrentRoom.PlayerCount;
            if (!ROOOM && inroom)
            {
                string H = PhotonNetwork.CurrentRoom.Name;
                WEBHOOKMASSAGE($"{NAMES} Joined Room: {H} | Players: {players}/10");
            }

            if (ROOOM && !inroom)
            {
                WEBHOOKMASSAGE($"{NAMES} left code");
            }

            ROOOM = inroom;
        }

        void WEBHOOKMASSAGE(string content)
        {
            if (string.IsNullOrEmpty(WEBHOOK)) return;

            DateTime now = DateTime.Now;

            string embedJson = $@"
            {{
                ""embeds"": [
                 {{
                    ""title"": ""ASTRAS SELF TRACKER"",
                     ""description"": ""**{content}\n\nTime: {now:hh:mm tt} EST\nDate: {now:MM/dd/yyyy}\n------------------------\nMade By ASTRA\n------------------------**"",
                     ""color"": 16711680,
                     ""image"": {{
                       ""url"": """"
                     }}
                  }}
                ]
           }}";

            using (WebClient client = new WebClient())
            {
                client.Headers[HttpRequestHeader.ContentType] = "application/json";
                client.UploadString(WEBHOOK, "POST", embedJson);
            }
        }

    }
}