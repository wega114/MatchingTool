from pywinauto.application import Application
import warnings
import time
import os

warnings.filterwarnings('ignore')

app = Application(backend="uia").connect(title_re="Qualcomm Radio Control Tool")
app_dlg = app.Dialog

time.sleep(3)
#app_dlg.window(auto_id="PART_MaximizeButton", found_index=0).click_input(button='left')
###Step 1 : Select Target ###
app_dlg.child_window(auto_id="cmbTarget", control_type="ComboBox").select("MSM_MDM")
###QPSK
app_dlg.window(auto_id="cmbMSMMDMLibMode").select(2)