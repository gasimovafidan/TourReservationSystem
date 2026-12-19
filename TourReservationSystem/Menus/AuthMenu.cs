using System;
using System.Collections.Generic;
using System.Text;
using TourReservationSystem.Controllers;
using TourReservationSystem.Enums;
using TourReservationSystem.Helpers;

namespace TourReservationSystem.Menus
{
    public class AuthMenu
    {
        private readonly UserController _userController;
        private readonly MainMenu _mainMenu;

        public AuthMenu(
            UserController userController,
            MainMenu mainMenu)
        {
            _userController = userController;
            _mainMenu = mainMenu;
        }

        public void Show()
        {
            while (true)
            {
                Console.WriteLine("===== TOUR RESERVATION SYSTEM =====");
                Console.WriteLine("1. Register");
                Console.WriteLine("2. Login");
                Console.WriteLine("0. Exit");

                AuthMenuOption choice =
                    InputHelper.ReadMenuOption<AuthMenuOption>();

                switch (choice)
                {
                    case AuthMenuOption.Register:
                        _userController.Register();
                        break;

                    case AuthMenuOption.Login:
                        if (_userController.Login())
                        {
                            try
                            {
                                _mainMenu.Show();
                            }
                            finally
                            {
                                _userController.Logout();
                            }
                        }
                        break;

                    case AuthMenuOption.Exit:
                        Console.WriteLine("Goodbye!");
                        return;
                }
            }
        }
    }
}
