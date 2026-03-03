using System;
using System.Media;
using System.Text;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Threading;

namespace Prescript
{   
    public class Scrambler
    {
        private readonly TextBlock _textBlock;
        private readonly DispatcherTimer _scramblerTimer;
        private readonly SoundPlayer _soundPlayer = new SoundPlayer();
        private readonly Random _rngScrambler = new Random();

        private DateTime _startTime;
        private string _currentText;

        private const int SCRAMBLE_SPEED = 50;
        private const double SCRAMBLE_DURATION = 0.5;
        private const double REVEAL_DURATION = 1.5;
        private const double DEFAULT_FONT = 20;
        private readonly string _chars = "@HIJ_LM%OPQR^WX#YZa#b+";

        public Scrambler(TextBlock targetTextBlock, string audioPath)
        {
            _textBlock = targetTextBlock;

            _scramblerTimer = new DispatcherTimer
            {
                Interval = TimeSpan.FromMilliseconds(SCRAMBLE_SPEED)
            };
            _scramblerTimer.Tick += OnTick;

            _soundPlayer.SoundLocation = audioPath;
            _soundPlayer.Load();
        }

        public void Start(string text)
        {
            _currentText = text;
            _startTime = DateTime.Now;
            _scramblerTimer.Stop();

            _soundPlayer.Stop();
            _soundPlayer.Play();
 
    
            _scramblerTimer.Start();
        }

        private void OnTick(object sender, EventArgs e)
        {
            _textBlock.Text = String.Empty; 
            double elapsed = (DateTime.Now - _startTime).TotalSeconds;

            if (elapsed < SCRAMBLE_DURATION)
            {
                var sb = new StringBuilder(_currentText.Length);

                for (int i = 0; i < _currentText.Length; i++)
                {
                    sb.Append(RandomChar());
                } 

                _textBlock.Text = "_" + sb.ToString() + "_";
                return;
            }

            double progress = Math.Min((elapsed - SCRAMBLE_DURATION) / REVEAL_DURATION, 1);
            int revealCount = (int)Math.Floor(progress * _currentText.Length);

            var builder = new StringBuilder(_currentText.Length);

            for (int i = 0; i < _currentText.Length; i++)
            {
                builder.Append(i < revealCount ? _currentText[i] : RandomChar());
            }

            _textBlock.Text = "_" + builder.ToString() + "_";

            if (progress >= 1)
            {
                _scramblerTimer.Stop();
                _textBlock.Text = "_" + _currentText + "_";
                _soundPlayer.Stop();
            }
        }

        private char RandomChar()
        {
            return _chars[_rngScrambler.Next(_chars.Length)];
        }
    }
    
}
