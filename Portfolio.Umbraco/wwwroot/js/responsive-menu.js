//==================================================================================================
// Script: responsive-menu.js
// Author Jimmie Magnusson
// Description:
//
// This demo script converts regular navigation menus to dropdown menus and back depending on the
// value of a CSS variable.
//==================================================================================================

//==================================================================================================
// Events
//==================================================================================================

// Subscribe to the document ready event
document.addEventListener("DOMContentLoaded", () => {
  try {
    const menusToConvert =
      [
        new MenuData(
          "primary-navigation-menu",
          "--convert-primary-navigation-menu-to-hamburger-menu",
          "horizontal-menu",
          "dropdown-menu")
      ];

    new DropdownMenuConverter(menusToConvert).Enable();
  }
  catch (exception) {
    console.error("responsive-menu.js: An error occurred: " + exception.message)
  }
});

// ==========================================================================
// Class: DropdownMenuConverter
//
// A class that converts regular navigation menus to dropdown menus and 
// back again depending on the value of CSS variables.
// ==========================================================================
class DropdownMenuConverter
{
  // ==========================================================================
  // Fields
  // ==========================================================================

  // A handler for the menu conversion (used for event unsubscription)
  #convertMenusHandler = null

  // An array of menus to convert (MenuData objects)
  #menus = null; 

  // ==========================================================================
  // Constructors
  // ==========================================================================

  // A constructor that takes an array of MenuData objects.
  constructor(menusToConvert)
  {
    this.#convertMenusHandler = this.#ConvertMenus.bind(this);
    this.#menus = menusToConvert;
  }

  // ==========================================================================
  // Methods
  // ==========================================================================

  // Loops all menus and attempts to convert them
  #ConvertMenus() {
    this.#menus.forEach(menuData => {
      // 0 = Convert to regular menu
      // 1 = Convert to dropdown menu
      const value = getComputedStyle(document.documentElement)
        .getPropertyValue(menuData.CssCheckVariableName)
        .trim();

      if (value === "1") {
        this.#TryConvertToDropdownMenu(menuData);
      }
      else if (value === "0") {
        this.#TryConvertToRegularMenu(menuData)
      }
      else {
        console.warn(`responsive-menu.js: CSS variable '${menuData.CssCheckVariableName}' has an invalid value ('${value}'). Expected values are '0' or '1'.`);
      }
    });
  }

  // Disables the menu conversion functionality.
  Disable() {
    window.removeEventListener("resize", this.#convertMenusHandler);
  }

  // Enables the menu conversion functionality.
  Enable() {
    this.#ConvertMenus();
    window.addEventListener("resize", this.#convertMenusHandler);
  }

  // Converts from a regular navigation menu to a dropdown menu
  #TryConvertToDropdownMenu(menuData) {
    const menuElement = document.getElementById(menuData.MenuIdString);

    if (!menuElement) {
      console.warn(`responsive-menu.js: Menu with ID '${menuData.MenuIdString}' not found.`);
      return;
    }

    if (!menuElement.classList.contains(menuData.DropdownMenuClass)) {
      // Create the hamburger icon
      const hamburgerIconElement = document.createElement("div");
      hamburgerIconElement.id = `${menuData.MenuIdString}-dropdown-menu-icon`;
      hamburgerIconElement.classList.add("dropdown-menu-icon");

      for (let i = 0; i < 3; i++) {
        const stripeElement = document.createElement("span");
        stripeElement.classList.add("dropdown-menu-icon-stripe");
        hamburgerIconElement.appendChild(stripeElement);
      }

      menuElement.prepend(hamburgerIconElement);

      // Modify primary navigation menu
      menuElement.classList.remove(menuData.HorizontalMenuClass);
      menuElement.classList.add(menuData.DropdownMenuClass);
      menuElement.setAttribute("tabindex", "0");
    }
  }

  // Converts from a dropdown menu to a regular navigation menu
  #TryConvertToRegularMenu(menuData)
  {
    const menuElement = document.getElementById(menuData.MenuIdString);

    if (!menuElement) {
      console.warn(`responsive-menu.js: Menu with ID '${menuData.MenuIdString}' not found.`);
      return;
    }

    if (menuElement.classList.contains(menuData.DropdownMenuClass)) {
      // Delete the hamburger icon
      const hamburgerIconElement = document.getElementById(`${menuData.MenuIdString}-dropdown-menu-icon`);

      if (hamburgerIconElement) {
        hamburgerIconElement.remove();
      }

      // Modify primary navigation menu      
      menuElement.classList.remove(menuData.DropdownMenuClass);
      menuElement.classList.add(menuData.HorizontalMenuClass);
      menuElement.removeAttribute("tabindex");
    }
  }
}

// ==========================================================================
// Class: MenuData
//
// A class that holds the ID string of the menu to convert as well as the 
// CSS variable (values 0 or 1) to use to determine when to convert the menu.
// ==========================================================================
class MenuData
{
  // ==========================================================================
  // Public variables
  // ==========================================================================

  // The name of the CSS variable (values 0 or 1) to use to determine when to convert the menu.
  CssCheckVariableName = "";

  // The CSS class name for a dropdown menu.
  DropdownMenuClass = "";

  // The CSS class name for a horizontal menu.
  HorizontalMenuClass = "";

  // The id string for the navigation menu.
  MenuIdString = "";

  // ==========================================================================
  // Constructors
  // ==========================================================================

  // A constructor that takes the ID of the menu, the CSS variable name to determine when to convert the menu, and the CSS class names for horizontal and dropdown menus.
  constructor(menuIdString, cssCheckVariableName, horizontalMenuClass, DropdownMenuClass)
  {
    if (!menuIdString) {
      throw new Error("MenuData: 'menuIdString' must be a non-empty string.");
    }

    if (!cssCheckVariableName) {
      throw new Error("MenuData: 'cssCheckVariableName' must be a non-empty string.");
    }

    if (!horizontalMenuClass) {
      throw new Error("MenuData: 'horizontalMenuClass' must be a non-empty string.");
    }

    if (!dropdownMenuClass) {
      throw new Error("MenuData: 'dropdownMenuClass' must be a non-empty string.");
    }

    this.MenuIdString = menuIdString;
    this.CssCheckVariableName = cssCheckVariableName;
    this.HorizontalMenuClass = horizontalMenuClass;
    this.DropdownMenuClass = DropdownMenuClass;
  }
}