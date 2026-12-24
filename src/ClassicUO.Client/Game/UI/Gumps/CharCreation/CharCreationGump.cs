// SPDX-License-Identifier: BSD-2-Clause

using System.Linq;
using ClassicUO.Game.GameObjects;
using ClassicUO.Game.Scenes;
using ClassicUO.Game.UI.Gumps.Login;

namespace ClassicUO.Game.UI.Gumps.CharCreation
{
    public class CharCreationGump : Gump
    {
        /// <summary>
        /// Page of the message box, after the pages of every <see cref="CharCreationStep"/>.
        /// </summary>
        private const int MESSAGE_PAGE = (int) CharCreationStep.ChooseCity + 1;

        private PlayerMobile _character;
        private int _cityIndex;
        private CharCreationStep _currentStep;
        private LoadingGump _loadingGump;
        private readonly LoginScene _loginScene;

        public CharCreationGump(World world, LoginScene scene) : base(world, 0, 0)
        {
            _loginScene = scene;
            CanCloseWithRightClick = false;
            ShowStep(CharCreationStep.Appearance, new CreateCharAppearanceGump(world));
        }

        /// <summary>
        /// Takes the finished appearance and moves on to the starting points.
        /// </summary>
        public void SetCharacter(PlayerMobile character)
        {
            _character = character;
            ShowStep(CharCreationStep.ChooseStart, new CreateCharStartGump(World, SetStartingPoint));
        }

        /// <summary>
        /// Moves on to the starting town. The stats and skills must already be on the character.
        /// </summary>
        public void ChooseCity() => ShowStep(CharCreationStep.ChooseCity, new CreateCharSelectionCityGump(World, _loginScene));

        public void SetCity(int cityIndex) => _cityIndex = cityIndex;

        /// <summary>
        /// Sends the character to the server. Profession 0 tells it to use the stats and skills sent.
        /// </summary>
        public void CreateCharacter() => _loginScene.CreateCharacter(_character, _cityIndex, 0);

        /// <summary>
        /// Goes back one screen, which still has everything the player entered.
        /// </summary>
        public void StepBack()
        {
            if (_currentStep == CharCreationStep.Appearance)
            {
                _loginScene.StepBack();

                return;
            }

            _currentStep--;
            ChangePage((int) _currentStep);
        }

        public void ShowMessage(string message)
        {
            int currentPage = ActivePage;

            if (_loadingGump != null)
            {
                Remove(_loadingGump);
            }

            Add(_loadingGump = new LoadingGump(World, message, LoginButtons.OK, a => ChangePage(currentPage)), MESSAGE_PAGE);
            ChangePage(MESSAGE_PAGE);
        }

        private void SetStartingPoint(StartingPoint start) => ShowStep(CharCreationStep.ChooseBuild, new CreateCharBuildGump(World, _character, start));

        private void ShowStep(CharCreationStep step, Gump screen)
        {
            int page = (int) step;

            Remove(Children.FirstOrDefault(c => c.Page == page));
            Add(screen, page);

            _currentStep = step;
            ChangePage(page);
        }

        /// <summary>
        /// The screens in order. Each value is also the screen's page, and page 0 would show on all of them.
        /// </summary>
        private enum CharCreationStep
        {
            Appearance = 1,
            ChooseStart,
            ChooseBuild,
            ChooseCity
        }
    }
}
