from pywinauto.application import Application
import warnings
import time
import os
import pyautogui as pag

warnings.filterwarnings('ignore')

app = Application(backend="uia").connect(title_re="Qualcomm Radio Control Tool")
app_dlg = app.Dialog

###Step 5 : Select Cellular ###
app_dlg.window(auto_id="cmbCategories").select(3)

###Step 6 : Push LTE ###
app_dlg.window(title="LTE", auto_id="expTechExpander").click_input()

### Step 7 : Push LTE RF Test Sub 0
app_dlg.window(auto_id="PART_CloseButton", found_index=2).click_input(button='right')
app.Dialog.window(title="LTE RF Test Sub 0", auto_id="txbControlName").click_input()
app_dlg.window(auto_id="PART_ZoomOutButton", found_index=0).click_input(button='left')
app_dlg.window(auto_id="PART_ZoomOutButton", found_index=0).click_input(button='left')
app_dlg.window(auto_id="PART_ZoomOutButton", found_index=0).click_input(button='left')