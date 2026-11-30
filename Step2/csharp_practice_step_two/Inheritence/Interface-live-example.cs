using System;

namespace RemotingSystem
{
    interface IRemote
    {
        void powerOn();

        void changeChannel(int channelNumber);

        void IncreaseVolume();
    }

    class SonyRemote : IRemote
    {
        public void powerOn()
        {
            Console.WriteLine("Sony tv is now ON");
        }

        public void changeChannel(int channelNumber)
        {
            Console.WriteLine($"Sony tv change to channel {channelNumber}");
        }

        public void IncreaseVolume()
        {
            Console.WriteLine("Sony tv volume increased");
        }
    }

    class Program
    {
        static void Main()
        {
            IRemote sony = new SonyRemote();
            sony.powerOn();
            sony.changeChannel(2);
            sony.IncreaseVolume();
        }
    }
}