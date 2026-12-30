using DevExpress.Mvvm;
using DevExpress.Mvvm.UI.Interactivity;
using DevExpress.Xpf.Grid;
using System.Windows;
using System.Windows.Input;

namespace DevExpress.Example01.SearchBehavior {
    
    public class SearchBehavior : Behavior<GridControl> {

        protected SearchWindow _SearchWindow;
        KeyBinding searchKeyBinding;
        KeyBinding hideSearchKeyBinding;

        #region Commands

        #region SearchCommand

        protected DelegateCommand _Search;

        public DelegateCommand Search {
            get {
                if(this._Search == null) {
                    this._Search = new DelegateCommand(this.SearchExecute);
                }

                return this._Search;
            }
        }

        protected void SearchExecute() {
            if(this._SearchWindow == null) {
                this._SearchWindow = new SearchWindow(this.AssociatedObject);
                this._SearchWindow.Owner = Window.GetWindow(this.AssociatedObject);

            }

            this._SearchWindow.Show();
        }

        #endregion SearchCommand

        #region HideSearch

        protected DelegateCommand _HideSearch;

        public DelegateCommand HideSearch {
            get {
                if(this._HideSearch == null) {
                    this._HideSearch = new DelegateCommand(this.HideSearchExecute);
                }

                return this._HideSearch;
            }
        }

        protected void HideSearchExecute() {
            if(this._SearchWindow != null) {
                this._SearchWindow.Close();
            }
        }

        #endregion HideSearch
 
        #endregion Commands

        protected override void OnAttached() {
            base.OnAttached();
            this.searchKeyBinding = new KeyBinding(this.Search, new KeyGesture(Key.F, ModifierKeys.Control));
            this.hideSearchKeyBinding = new KeyBinding(this.HideSearch, new KeyGesture(Key.Escape));
            this.AssociatedObject.InputBindings.Add(this.searchKeyBinding);
            this.AssociatedObject.InputBindings.Add(this.hideSearchKeyBinding);
        }

        protected override void OnDetaching() {
            this.AssociatedObject.InputBindings.Remove(this.searchKeyBinding);
            this.AssociatedObject.InputBindings.Remove(this.hideSearchKeyBinding);
            if(this._SearchWindow != null) {
                this._SearchWindow.ForceClose();
                this._SearchWindow = null;
            }
            base.OnDetaching();
        }

    }
}
