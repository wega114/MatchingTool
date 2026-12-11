from pywinauto.application import Application
import warnings
import time
import os

warnings.filterwarnings('ignore')

app = Application(backend="uia").connect(title_re="Qualcomm Radio Control Tool")
app_dlg = app.Dialog

###Step 2 : Select com port ###
app_dlg.window(auto_id="cmbCom").click_input()
app_dlg.window(auto_id="cmbCom").click_input()
app_dlg.window(auto_id="cmbCom").select(1)