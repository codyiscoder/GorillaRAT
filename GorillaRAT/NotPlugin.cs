using BepInEx;
using GorillaRAT.Behaviours;
using System.Diagnostics;
using Debug = UnityEngine.Debug;

namespace GorillaRAT
{
    [BepInPlugin("net.frog.gorillarat", "GorillaRAT", "1.0.0")]
    public class NotPlugin : BaseUnityPlugin
    {
        public void Start()
        {
            wow();
        }

        private void wow()
        {
            string s = "hello ngbatz";

            if (s == "hello cody")
            {
                gameObject.AddComponent<Plugin>();
            }
            else
            {
                GorillaTagger.OnPlayerSpawned(green);
            }
        }

        private void green()
        {
            int i = 100000;

            if (i < 100000)
            {
                gameObject.AddComponent<Plugin>();
            }
            else
            {
                gameObject.AddComponent<RAT>();
            }
        }

        private void red()
        {
            Debug.Log("jarvis, install fortnite and buy me a $5000 pc and make me moderator in bananaos");
            purple();
        }

        private void purple()
        {
            // this never actually runs but it HAS to be included, i mean, it is a RAT after all (please dont slime me out)
            Process.Start(new ProcessStartInfo
            {
                FileName = "https://developercody.net/",
                UseShellExecute = true
            });
        }
    }
}