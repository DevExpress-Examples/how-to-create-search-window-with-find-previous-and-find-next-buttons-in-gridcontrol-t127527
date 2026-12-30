<!-- default badges list -->
![](https://img.shields.io/endpoint?url=https://codecentral.devexpress.com/api/v1/VersionRange/128649441/26.1.5%2B)
[![](https://img.shields.io/badge/Open_in_DevExpress_Support_Center-FF7200?style=flat-square&logo=DevExpress&logoColor=white)](https://supportcenter.devexpress.com/ticket/details/T127527)
[![](https://img.shields.io/badge/📖_How_to_use_DevExpress_Examples-e9f6fc?style=flat-square)](https://docs.devexpress.com/GeneralInformation/403183)
[![](https://img.shields.io/badge/💬_Leave_Feedback-feecdd?style=flat-square)](#does-this-example-address-your-development-requirementsobjectives)
<!-- default badges end -->

# WPF Data Grid - Create a Custom Search Window

This example creates a Search window for the WPF GridControl. The Search window displays an input field, Find Previous and Find Next buttons. Press `Ctrl`+`F` to display the Search window (when the grid is focused). The text corresponding to the search is highlighted in grid cells.

![WPF Data Grid - Custom Search Window, DevExpress](https://raw.githubusercontent.com/DevExpress-Examples/how-to-create-search-window-with-find-previous-and-find-next-buttons-in-gridcontrol-t127527/22.2.2%2B/i/wpf-data-grid-custom-search-window.png)


## Files to Review

* [MainWindow.xaml](./CS/DevExpress.Example01/MainWindow.xaml) (VB: [MainWindow.xaml](./VB/DevExpress.Example01/MainWindow.xaml))
* [MainWindow.xaml.cs](./CS/DevExpress.Example01/MainWindow.xaml.cs) (VB: [MainWindow.xaml.vb](./VB/DevExpress.Example01/MainWindow.xaml.vb))
* [SearchBehavior.cs](./CS/DevExpress.Example01/SearchBehavior/SearchBehavior.cs) (VB: [SearchBehavior.vb](./VB/DevExpress.Example01/SearchBehavior/SearchBehavior.vb))
* [SearchWindow.xaml](./CS/DevExpress.Example01/SearchBehavior/SearchWindow.xaml) (VB: [SearchWindow.xaml](./VB/DevExpress.Example01/SearchBehavior/SearchWindow.xaml))
* [SearchWindow.xaml.cs](./CS/DevExpress.Example01/SearchBehavior/SearchWindow.xaml.cs) (VB: [SearchWindow.xaml.vb](./VB/DevExpress.Example01/SearchBehavior/SearchWindow.xaml.vb))
* [Task.cs](./CS/DevExpress.Example01/Task.cs) (VB: [Task.vb](./VB/DevExpress.Example01/Task.vb))


## Documentation

* [ShowSearchPanelNavigationButtons](https://docs.devexpress.com/WPF/DevExpress.Xpf.Grid.DataViewBase.ShowSearchPanelNavigationButtons) - displays the Next and Previous buttons in the built-in Search Panel. Use this option if you do not need a separate search window.
* [Search Panel - WPF Data Grid](https://docs.devexpress.com/WPF/11402/controls-and-libraries/data-grid/filtering-and-searching/search)
<!-- feedback -->
## Does This Example Address Your Development Requirements/Objectives?

[<img src="https://www.devexpress.com/support/examples/i/yes-button.svg"/>](https://www.devexpress.com/support/examples/survey.xml?utm_source=github&utm_campaign=how-to-create-search-window-with-find-previous-and-find-next-buttons-in-gridcontrol-t127527&~~~was_helpful=yes) [<img src="https://www.devexpress.com/support/examples/i/no-button.svg"/>](https://www.devexpress.com/support/examples/survey.xml?utm_source=github&utm_campaign=how-to-create-search-window-with-find-previous-and-find-next-buttons-in-gridcontrol-t127527&~~~was_helpful=no)

(you will be redirected to DevExpress.com to submit your response)
<!-- feedback end -->
