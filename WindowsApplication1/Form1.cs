using System;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Runtime.CompilerServices;
using System.Text;
using System.Windows.Forms;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;

namespace WindowsApplication1;

[DesignerGenerated]
public class Form1 : Form
{
	private IContainer components;

	[AccessedThroughProperty("TabControl1")]
	private TabControl _TabControl1;

	[AccessedThroughProperty("TabPage1")]
	private TabPage _TabPage1;

	[AccessedThroughProperty("GroupBox_保存名設定")]
	private GroupBox _GroupBox_保存名設定;

	[AccessedThroughProperty("RadioButton_タイトル同")]
	private RadioButton _RadioButton_タイトル同;

	[AccessedThroughProperty("RadioButton_ファイル名同")]
	private RadioButton _RadioButton_ファイル名同;

	[AccessedThroughProperty("GroupBox_タイトル選択")]
	private GroupBox _GroupBox_タイトル選択;

	[AccessedThroughProperty("ComboBox_タイトル選択")]
	private ComboBox _ComboBox_タイトル選択;

	[AccessedThroughProperty("GroupBox_GB読込")]
	private GroupBox _GroupBox_GB読込;

	[AccessedThroughProperty("TextBox_ファイル名")]
	private TextBox _TextBox_ファイル名;

	[AccessedThroughProperty("Button_参照")]
	private Button _Button_参照;

	[AccessedThroughProperty("Label3")]
	private Label _Label3;

	[AccessedThroughProperty("GroupBox_GBS作成情報")]
	private GroupBox _GroupBox_GBS作成情報;

	[AccessedThroughProperty("TextBox_効果音数")]
	private TextBox _TextBox_効果音数;

	[AccessedThroughProperty("TextBox_BGM数")]
	private TextBox _TextBox_BGM数;

	[AccessedThroughProperty("Label23")]
	private Label _Label23;

	[AccessedThroughProperty("Label22")]
	private Label _Label22;

	[AccessedThroughProperty("TextBox_ROM情報_タイトル")]
	private TextBox _TextBox_ROM情報_タイトル;

	[AccessedThroughProperty("Label1")]
	private Label _Label1;

	[AccessedThroughProperty("GroupBox3")]
	private GroupBox _GroupBox3;

	[AccessedThroughProperty("TextBox_GBSサイズ")]
	private TextBox _TextBox_GBSサイズ;

	[AccessedThroughProperty("Label4")]
	private Label _Label4;

	[AccessedThroughProperty("Label2")]
	private Label _Label2;

	[AccessedThroughProperty("TextBox_開始曲")]
	private TextBox _TextBox_開始曲;

	[AccessedThroughProperty("Label10")]
	private Label _Label10;

	[AccessedThroughProperty("TextBox_VER")]
	private TextBox _TextBox_VER;

	[AccessedThroughProperty("Label9")]
	private Label _Label9;

	[AccessedThroughProperty("TextBox_stak")]
	private TextBox _TextBox_stak;

	[AccessedThroughProperty("スタック")]
	private Label _スタック;

	[AccessedThroughProperty("TextBox_load")]
	private TextBox _TextBox_load;

	[AccessedThroughProperty("TextBox_init")]
	private TextBox _TextBox_init;

	[AccessedThroughProperty("Label7")]
	private Label _Label7;

	[AccessedThroughProperty("TextBox_play")]
	private TextBox _TextBox_play;

	[AccessedThroughProperty("Label6")]
	private Label _Label6;

	[AccessedThroughProperty("Label5")]
	private Label _Label5;

	[AccessedThroughProperty("Button_GBS保存")]
	private Button _Button_GBS保存;

	[AccessedThroughProperty("TextBox_コメント")]
	private TextBox _TextBox_コメント;

	[AccessedThroughProperty("TabPage2")]
	private TabPage _TabPage2;

	[AccessedThroughProperty("GroupBox7")]
	private GroupBox _GroupBox7;

	[AccessedThroughProperty("Label90")]
	private Label _Label90;

	[AccessedThroughProperty("GroupBox_hes情報")]
	private GroupBox _GroupBox_hes情報;

	[AccessedThroughProperty("TextBox_BGM_効果音数")]
	private TextBox _TextBox_BGM_効果音数;

	[AccessedThroughProperty("Label88")]
	private Label _Label88;

	[AccessedThroughProperty("TextBox_BGM_BGM数")]
	private TextBox _TextBox_BGM_BGM数;

	[AccessedThroughProperty("Label87")]
	private Label _Label87;

	[AccessedThroughProperty("TextBox_BGM_タイトル")]
	private TextBox _TextBox_BGM_タイトル;

	[AccessedThroughProperty("Label24")]
	private Label _Label24;

	[AccessedThroughProperty("GroupBox_曲順編集")]
	private GroupBox _GroupBox_曲順編集;

	[AccessedThroughProperty("Button_クリア")]
	private Button _Button_クリア;

	[AccessedThroughProperty("Label92")]
	private Label _Label92;

	[AccessedThroughProperty("Button_保存")]
	private Button _Button_保存;

	[AccessedThroughProperty("ListView_可能BGM")]
	private ListView _ListView_可能BGM;

	[AccessedThroughProperty("TextBox60")]
	private TextBox _TextBox60;

	[AccessedThroughProperty("TextBox45")]
	private TextBox _TextBox45;

	[AccessedThroughProperty("TextBox30")]
	private TextBox _TextBox30;

	[AccessedThroughProperty("TextBox15")]
	private TextBox _TextBox15;

	[AccessedThroughProperty("TextBox59")]
	private TextBox _TextBox59;

	[AccessedThroughProperty("TextBox44")]
	private TextBox _TextBox44;

	[AccessedThroughProperty("TextBox29")]
	private TextBox _TextBox29;

	[AccessedThroughProperty("TextBox14")]
	private TextBox _TextBox14;

	[AccessedThroughProperty("TextBox58")]
	private TextBox _TextBox58;

	[AccessedThroughProperty("TextBox43")]
	private TextBox _TextBox43;

	[AccessedThroughProperty("TextBox28")]
	private TextBox _TextBox28;

	[AccessedThroughProperty("TextBox13")]
	private TextBox _TextBox13;

	[AccessedThroughProperty("TextBox57")]
	private TextBox _TextBox57;

	[AccessedThroughProperty("TextBox42")]
	private TextBox _TextBox42;

	[AccessedThroughProperty("TextBox27")]
	private TextBox _TextBox27;

	[AccessedThroughProperty("TextBox12")]
	private TextBox _TextBox12;

	[AccessedThroughProperty("TextBox56")]
	private TextBox _TextBox56;

	[AccessedThroughProperty("TextBox41")]
	private TextBox _TextBox41;

	[AccessedThroughProperty("TextBox26")]
	private TextBox _TextBox26;

	[AccessedThroughProperty("TextBox11")]
	private TextBox _TextBox11;

	[AccessedThroughProperty("TextBox55")]
	private TextBox _TextBox55;

	[AccessedThroughProperty("TextBox40")]
	private TextBox _TextBox40;

	[AccessedThroughProperty("TextBox25")]
	private TextBox _TextBox25;

	[AccessedThroughProperty("TextBox10")]
	private TextBox _TextBox10;

	[AccessedThroughProperty("TextBox54")]
	private TextBox _TextBox54;

	[AccessedThroughProperty("TextBox39")]
	private TextBox _TextBox39;

	[AccessedThroughProperty("TextBox24")]
	private TextBox _TextBox24;

	[AccessedThroughProperty("TextBox9")]
	private TextBox _TextBox9;

	[AccessedThroughProperty("TextBox53")]
	private TextBox _TextBox53;

	[AccessedThroughProperty("TextBox38")]
	private TextBox _TextBox38;

	[AccessedThroughProperty("TextBox23")]
	private TextBox _TextBox23;

	[AccessedThroughProperty("TextBox8")]
	private TextBox _TextBox8;

	[AccessedThroughProperty("TextBox52")]
	private TextBox _TextBox52;

	[AccessedThroughProperty("TextBox37")]
	private TextBox _TextBox37;

	[AccessedThroughProperty("TextBox22")]
	private TextBox _TextBox22;

	[AccessedThroughProperty("TextBox7")]
	private TextBox _TextBox7;

	[AccessedThroughProperty("TextBox51")]
	private TextBox _TextBox51;

	[AccessedThroughProperty("TextBox36")]
	private TextBox _TextBox36;

	[AccessedThroughProperty("TextBox21")]
	private TextBox _TextBox21;

	[AccessedThroughProperty("TextBox6")]
	private TextBox _TextBox6;

	[AccessedThroughProperty("TextBox50")]
	private TextBox _TextBox50;

	[AccessedThroughProperty("TextBox35")]
	private TextBox _TextBox35;

	[AccessedThroughProperty("TextBox20")]
	private TextBox _TextBox20;

	[AccessedThroughProperty("TextBox5")]
	private TextBox _TextBox5;

	[AccessedThroughProperty("TextBox49")]
	private TextBox _TextBox49;

	[AccessedThroughProperty("TextBox34")]
	private TextBox _TextBox34;

	[AccessedThroughProperty("TextBox19")]
	private TextBox _TextBox19;

	[AccessedThroughProperty("TextBox4")]
	private TextBox _TextBox4;

	[AccessedThroughProperty("TextBox48")]
	private TextBox _TextBox48;

	[AccessedThroughProperty("TextBox33")]
	private TextBox _TextBox33;

	[AccessedThroughProperty("TextBox18")]
	private TextBox _TextBox18;

	[AccessedThroughProperty("TextBox3")]
	private TextBox _TextBox3;

	[AccessedThroughProperty("TextBox47")]
	private TextBox _TextBox47;

	[AccessedThroughProperty("TextBox32")]
	private TextBox _TextBox32;

	[AccessedThroughProperty("TextBox17")]
	private TextBox _TextBox17;

	[AccessedThroughProperty("TextBox2")]
	private TextBox _TextBox2;

	[AccessedThroughProperty("TextBox46")]
	private TextBox _TextBox46;

	[AccessedThroughProperty("TextBox31")]
	private TextBox _TextBox31;

	[AccessedThroughProperty("TextBox16")]
	private TextBox _TextBox16;

	[AccessedThroughProperty("TextBox1")]
	private TextBox _TextBox1;

	[AccessedThroughProperty("Label98")]
	private Label _Label98;

	[AccessedThroughProperty("Label96")]
	private Label _Label96;

	[AccessedThroughProperty("Label94")]
	private Label _Label94;

	[AccessedThroughProperty("Label89")]
	private Label _Label89;

	[AccessedThroughProperty("Label26")]
	private Label _Label26;

	[AccessedThroughProperty("Label56")]
	private Label _Label56;

	[AccessedThroughProperty("Label34")]
	private Label _Label34;

	[AccessedThroughProperty("Label97")]
	private Label _Label97;

	[AccessedThroughProperty("Label95")]
	private Label _Label95;

	[AccessedThroughProperty("Label93")]
	private Label _Label93;

	[AccessedThroughProperty("Label25")]
	private Label _Label25;

	[AccessedThroughProperty("Label57")]
	private Label _Label57;

	[AccessedThroughProperty("Label41")]
	private Label _Label41;

	[AccessedThroughProperty("Label58")]
	private Label _Label58;

	[AccessedThroughProperty("Label28")]
	private Label _Label28;

	[AccessedThroughProperty("Label59")]
	private Label _Label59;

	[AccessedThroughProperty("Label42")]
	private Label _Label42;

	[AccessedThroughProperty("Label60")]
	private Label _Label60;

	[AccessedThroughProperty("Label35")]
	private Label _Label35;

	[AccessedThroughProperty("Label61")]
	private Label _Label61;

	[AccessedThroughProperty("Label43")]
	private Label _Label43;

	[AccessedThroughProperty("Label62")]
	private Label _Label62;

	[AccessedThroughProperty("Label30")]
	private Label _Label30;

	[AccessedThroughProperty("Label63")]
	private Label _Label63;

	[AccessedThroughProperty("Label44")]
	private Label _Label44;

	[AccessedThroughProperty("Label64")]
	private Label _Label64;

	[AccessedThroughProperty("Label36")]
	private Label _Label36;

	[AccessedThroughProperty("Label65")]
	private Label _Label65;

	[AccessedThroughProperty("Label45")]
	private Label _Label45;

	[AccessedThroughProperty("Label66")]
	private Label _Label66;

	[AccessedThroughProperty("Label27")]
	private Label _Label27;

	[AccessedThroughProperty("Label67")]
	private Label _Label67;

	[AccessedThroughProperty("Label46")]
	private Label _Label46;

	[AccessedThroughProperty("Label68")]
	private Label _Label68;

	[AccessedThroughProperty("Label37")]
	private Label _Label37;

	[AccessedThroughProperty("Label69")]
	private Label _Label69;

	[AccessedThroughProperty("Label47")]
	private Label _Label47;

	[AccessedThroughProperty("Label70")]
	private Label _Label70;

	[AccessedThroughProperty("Label31")]
	private Label _Label31;

	[AccessedThroughProperty("Label71")]
	private Label _Label71;

	[AccessedThroughProperty("Label48")]
	private Label _Label48;

	[AccessedThroughProperty("Label72")]
	private Label _Label72;

	[AccessedThroughProperty("Label38")]
	private Label _Label38;

	[AccessedThroughProperty("Label73")]
	private Label _Label73;

	[AccessedThroughProperty("Label49")]
	private Label _Label49;

	[AccessedThroughProperty("Label74")]
	private Label _Label74;

	[AccessedThroughProperty("Label50")]
	private Label _Label50;

	[AccessedThroughProperty("Label75")]
	private Label _Label75;

	[AccessedThroughProperty("Label85")]
	private Label _Label85;

	[AccessedThroughProperty("Label55")]
	private Label _Label55;

	[AccessedThroughProperty("Label32")]
	private Label _Label32;

	[AccessedThroughProperty("Label84")]
	private Label _Label84;

	[AccessedThroughProperty("Label76")]
	private Label _Label76;

	[AccessedThroughProperty("Label33")]
	private Label _Label33;

	[AccessedThroughProperty("Label51")]
	private Label _Label51;

	[AccessedThroughProperty("Label83")]
	private Label _Label83;

	[AccessedThroughProperty("Label77")]
	private Label _Label77;

	[AccessedThroughProperty("Label54")]
	private Label _Label54;

	[AccessedThroughProperty("Label39")]
	private Label _Label39;

	[AccessedThroughProperty("Label82")]
	private Label _Label82;

	[AccessedThroughProperty("Label78")]
	private Label _Label78;

	[AccessedThroughProperty("Label40")]
	private Label _Label40;

	[AccessedThroughProperty("Label52")]
	private Label _Label52;

	[AccessedThroughProperty("Label81")]
	private Label _Label81;

	[AccessedThroughProperty("Label79")]
	private Label _Label79;

	[AccessedThroughProperty("Label53")]
	private Label _Label53;

	[AccessedThroughProperty("Label80")]
	private Label _Label80;

	[AccessedThroughProperty("Label29")]
	private Label _Label29;

	[AccessedThroughProperty("GroupBox_現在曲順番")]
	private GroupBox _GroupBox_現在曲順番;

	[AccessedThroughProperty("ListView_現在BGM")]
	private ListView _ListView_現在BGM;

	[AccessedThroughProperty("GroupBox_HES読込")]
	private GroupBox _GroupBox_HES読込;

	[AccessedThroughProperty("Button1")]
	private Button _Button1;

	[AccessedThroughProperty("TextBox_BGM_ファイル名")]
	private TextBox _TextBox_BGM_ファイル名;

	[AccessedThroughProperty("Label86")]
	private Label _Label86;

	[AccessedThroughProperty("SaveFileDialog1")]
	private SaveFileDialog _SaveFileDialog1;

	[AccessedThroughProperty("Label11")]
	private Label _Label11;

	[AccessedThroughProperty("TextBox_TMC")]
	private TextBox _TextBox_TMC;

	[AccessedThroughProperty("Label8")]
	private Label _Label8;

	[AccessedThroughProperty("TextBox_TMA")]
	private TextBox _TextBox_TMA;

	[AccessedThroughProperty("GroupBox1")]
	private GroupBox _GroupBox1;

	[AccessedThroughProperty("Label14")]
	private Label _Label14;

	[AccessedThroughProperty("Label13")]
	private Label _Label13;

	[AccessedThroughProperty("Label12")]
	private Label _Label12;

	[AccessedThroughProperty("TextBox_GBS_コピーライト")]
	private TextBox _TextBox_GBS_コピーライト;

	[AccessedThroughProperty("TextBox_GBS_アーティスト")]
	private TextBox _TextBox_GBS_アーティスト;

	[AccessedThroughProperty("TextBox_GBS_タイトル")]
	private TextBox _TextBox_GBS_タイトル;

	[AccessedThroughProperty("TextBox_曲数")]
	private TextBox _TextBox_曲数;

	[AccessedThroughProperty("Label15")]
	private Label _Label15;

	[AccessedThroughProperty("曲名文字数")]
	private Label _曲名文字数;

	[AccessedThroughProperty("コピーライト文字数")]
	private Label _コピーライト文字数;

	[AccessedThroughProperty("アーティスト文字数")]
	private Label _アーティスト文字数;

	[AccessedThroughProperty("GroupBox_効果音設定")]
	private GroupBox _GroupBox_効果音設定;

	[AccessedThroughProperty("RB_効果音削除しない")]
	private RadioButton _RB_効果音削除しない;

	[AccessedThroughProperty("RB_効果音削除する")]
	private RadioButton _RB_効果音削除する;

	private int タイトル数;

	private byte[] ArDataGB;

	private int F_No;

	private bool CRC一致;

	private byte[] ArDataGBS;

	private byte[] ArDataGBS_songname;

	private byte[] ArDataGBS_aerthisut;

	private byte[] ArDataGBS_copyright;

	private string STcrc;

	private int Init_文字数;

	private int Init_開始アド;

	private byte[] Init_データ;

	private int Other_文字数;

	private int Other_開始アド;

	private byte[] Other_データ;

	private bool Otherの有無;

	private int ソングテーブル_文字数;

	private int ソングテーブル_開始アド;

	private byte[] ソングテーブル_データ;

	private bool ソングテーブルの有無;

	private string コピーアド範囲;

	private int バイト変更_文字数;

	private int[] バイト変更_アド;

	private byte[] バイト変更_データ;

	private bool バイト変更の有無;

	private int GB_サイズ;

	private int ナンバー;

	private int ＢＧＭ数;

	private int 効果音数;

	private bool タイトル表示;

	private int H3_バージョン;

	private int H4_曲数;

	private int H5_開始曲No;

	private int H6_LOAD_アド1;

	private int H7_LOAD_アド2;

	private int H8_INIT_アド1;

	private int H9_INIT_アド2;

	private int HA_プレイアド1;

	private int HB_プレイアド2;

	private int HC_スタックアド1;

	private int HD_スタックアド2;

	private int HE_ＴＭＡ;

	private int HF_ＴＭＣ;

	private int[] CRC32Table;

	private byte[] ArDataGBS2;

	private int initdata;

	private string GBSナンバー;

	private bool エラー;

	private byte[] GBS編集データ;

	private byte[] GBS保存データ;

	private byte[] 曲データ;

	private int ＢＧＭ数_DB;

	private int txt;

	private int エラーＮｏ;

	private bool 空白;

	private bool 曲の有無;

	internal virtual TabControl TabControl1
	{
		[DebuggerNonUserCode]
		get
		{
			return _TabControl1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TabControl1 = value;
		}
	}

	internal virtual TabPage TabPage1
	{
		[DebuggerNonUserCode]
		get
		{
			return _TabPage1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TabPage1 = value;
		}
	}

	internal virtual GroupBox GroupBox_保存名設定
	{
		[DebuggerNonUserCode]
		get
		{
			return _GroupBox_保存名設定;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_GroupBox_保存名設定 = value;
		}
	}

	internal virtual RadioButton RadioButton_タイトル同
	{
		[DebuggerNonUserCode]
		get
		{
			return _RadioButton_タイトル同;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_RadioButton_タイトル同 = value;
		}
	}

	internal virtual RadioButton RadioButton_ファイル名同
	{
		[DebuggerNonUserCode]
		get
		{
			return _RadioButton_ファイル名同;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_RadioButton_ファイル名同 = value;
		}
	}

	internal virtual GroupBox GroupBox_タイトル選択
	{
		[DebuggerNonUserCode]
		get
		{
			return _GroupBox_タイトル選択;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_GroupBox_タイトル選択 = value;
		}
	}

	internal virtual ComboBox ComboBox_タイトル選択
	{
		[DebuggerNonUserCode]
		get
		{
			return _ComboBox_タイトル選択;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_ComboBox_タイトル選択 != null)
			{
				_ComboBox_タイトル選択.SelectedIndexChanged -= ComboBox_タイトル選択_SelectedIndexChanged;
			}
			_ComboBox_タイトル選択 = value;
			if (_ComboBox_タイトル選択 != null)
			{
				_ComboBox_タイトル選択.SelectedIndexChanged += ComboBox_タイトル選択_SelectedIndexChanged;
			}
		}
	}

	internal virtual GroupBox GroupBox_GB読込
	{
		[DebuggerNonUserCode]
		get
		{
			return _GroupBox_GB読込;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_GroupBox_GB読込 = value;
		}
	}

	internal virtual TextBox TextBox_ファイル名
	{
		[DebuggerNonUserCode]
		get
		{
			return _TextBox_ファイル名;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			//IL_0016: Unknown result type (might be due to invalid IL or missing references)
			//IL_0020: Expected O, but got Unknown
			//IL_002e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0038: Expected O, but got Unknown
			//IL_0055: Unknown result type (might be due to invalid IL or missing references)
			//IL_005f: Expected O, but got Unknown
			//IL_006d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0077: Expected O, but got Unknown
			if (_TextBox_ファイル名 != null)
			{
				((Control)_TextBox_ファイル名).DragEnter -= new DragEventHandler(TextBox_ファイル名_DragEnter);
				((Control)_TextBox_ファイル名).DragDrop -= new DragEventHandler(TextBox_ファイル名_DragDrop);
			}
			_TextBox_ファイル名 = value;
			if (_TextBox_ファイル名 != null)
			{
				((Control)_TextBox_ファイル名).DragEnter += new DragEventHandler(TextBox_ファイル名_DragEnter);
				((Control)_TextBox_ファイル名).DragDrop += new DragEventHandler(TextBox_ファイル名_DragDrop);
			}
		}
	}

	internal virtual Button Button_参照
	{
		[DebuggerNonUserCode]
		get
		{
			return _Button_参照;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_Button_参照 != null)
			{
				((Control)_Button_参照).Click -= Button2_Click;
			}
			_Button_参照 = value;
			if (_Button_参照 != null)
			{
				((Control)_Button_参照).Click += Button2_Click;
			}
		}
	}

	internal virtual Label Label3
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label3;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label3 = value;
		}
	}

	internal virtual GroupBox GroupBox_GBS作成情報
	{
		[DebuggerNonUserCode]
		get
		{
			return _GroupBox_GBS作成情報;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_GroupBox_GBS作成情報 = value;
		}
	}

	internal virtual TextBox TextBox_効果音数
	{
		[DebuggerNonUserCode]
		get
		{
			return _TextBox_効果音数;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TextBox_効果音数 = value;
		}
	}

	internal virtual TextBox TextBox_BGM数
	{
		[DebuggerNonUserCode]
		get
		{
			return _TextBox_BGM数;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TextBox_BGM数 = value;
		}
	}

	internal virtual Label Label23
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label23;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label23 = value;
		}
	}

	internal virtual Label Label22
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label22;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label22 = value;
		}
	}

	internal virtual TextBox TextBox_ROM情報_タイトル
	{
		[DebuggerNonUserCode]
		get
		{
			return _TextBox_ROM情報_タイトル;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TextBox_ROM情報_タイトル = value;
		}
	}

	internal virtual Label Label1
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label1 = value;
		}
	}

	internal virtual GroupBox GroupBox3
	{
		[DebuggerNonUserCode]
		get
		{
			return _GroupBox3;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_GroupBox3 = value;
		}
	}

	internal virtual TextBox TextBox_GBSサイズ
	{
		[DebuggerNonUserCode]
		get
		{
			return _TextBox_GBSサイズ;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TextBox_GBSサイズ = value;
		}
	}

	internal virtual Label Label4
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label4;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label4 = value;
		}
	}

	internal virtual Label Label2
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label2;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label2 = value;
		}
	}

	internal virtual TextBox TextBox_開始曲
	{
		[DebuggerNonUserCode]
		get
		{
			return _TextBox_開始曲;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TextBox_開始曲 = value;
		}
	}

	internal virtual Label Label10
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label10;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label10 = value;
		}
	}

	internal virtual TextBox TextBox_VER
	{
		[DebuggerNonUserCode]
		get
		{
			return _TextBox_VER;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TextBox_VER = value;
		}
	}

	internal virtual Label Label9
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label9;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label9 = value;
		}
	}

	internal virtual TextBox TextBox_stak
	{
		[DebuggerNonUserCode]
		get
		{
			return _TextBox_stak;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TextBox_stak = value;
		}
	}

	internal virtual Label スタック
	{
		[DebuggerNonUserCode]
		get
		{
			return _スタック;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_スタック = value;
		}
	}

	internal virtual TextBox TextBox_load
	{
		[DebuggerNonUserCode]
		get
		{
			return _TextBox_load;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TextBox_load = value;
		}
	}

	internal virtual TextBox TextBox_init
	{
		[DebuggerNonUserCode]
		get
		{
			return _TextBox_init;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TextBox_init = value;
		}
	}

	internal virtual Label Label7
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label7;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label7 = value;
		}
	}

	internal virtual TextBox TextBox_play
	{
		[DebuggerNonUserCode]
		get
		{
			return _TextBox_play;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TextBox_play = value;
		}
	}

	internal virtual Label Label6
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label6;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label6 = value;
		}
	}

	internal virtual Label Label5
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label5;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label5 = value;
		}
	}

	internal virtual Button Button_GBS保存
	{
		[DebuggerNonUserCode]
		get
		{
			return _Button_GBS保存;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_Button_GBS保存 != null)
			{
				((Control)_Button_GBS保存).Click -= Button3_Click;
			}
			_Button_GBS保存 = value;
			if (_Button_GBS保存 != null)
			{
				((Control)_Button_GBS保存).Click += Button3_Click;
			}
		}
	}

	internal virtual TextBox TextBox_コメント
	{
		[DebuggerNonUserCode]
		get
		{
			return _TextBox_コメント;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TextBox_コメント = value;
		}
	}

	internal virtual TabPage TabPage2
	{
		[DebuggerNonUserCode]
		get
		{
			return _TabPage2;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TabPage2 = value;
		}
	}

	internal virtual GroupBox GroupBox7
	{
		[DebuggerNonUserCode]
		get
		{
			return _GroupBox7;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_GroupBox7 = value;
		}
	}

	internal virtual Label Label90
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label90;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label90 = value;
		}
	}

	internal virtual GroupBox GroupBox_hes情報
	{
		[DebuggerNonUserCode]
		get
		{
			return _GroupBox_hes情報;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_GroupBox_hes情報 = value;
		}
	}

	internal virtual TextBox TextBox_BGM_効果音数
	{
		[DebuggerNonUserCode]
		get
		{
			return _TextBox_BGM_効果音数;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TextBox_BGM_効果音数 = value;
		}
	}

	internal virtual Label Label88
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label88;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label88 = value;
		}
	}

	internal virtual TextBox TextBox_BGM_BGM数
	{
		[DebuggerNonUserCode]
		get
		{
			return _TextBox_BGM_BGM数;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TextBox_BGM_BGM数 = value;
		}
	}

	internal virtual Label Label87
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label87;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label87 = value;
		}
	}

	internal virtual TextBox TextBox_BGM_タイトル
	{
		[DebuggerNonUserCode]
		get
		{
			return _TextBox_BGM_タイトル;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TextBox_BGM_タイトル = value;
		}
	}

	internal virtual Label Label24
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label24;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label24 = value;
		}
	}

	internal virtual GroupBox GroupBox_曲順編集
	{
		[DebuggerNonUserCode]
		get
		{
			return _GroupBox_曲順編集;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_GroupBox_曲順編集 = value;
		}
	}

	internal virtual Button Button_クリア
	{
		[DebuggerNonUserCode]
		get
		{
			return _Button_クリア;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_Button_クリア != null)
			{
				((Control)_Button_クリア).Click -= Button4_Click;
			}
			_Button_クリア = value;
			if (_Button_クリア != null)
			{
				((Control)_Button_クリア).Click += Button4_Click;
			}
		}
	}

	internal virtual Label Label92
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label92;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label92 = value;
		}
	}

	internal virtual Button Button_保存
	{
		[DebuggerNonUserCode]
		get
		{
			return _Button_保存;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_Button_保存 != null)
			{
				((Control)_Button_保存).Click -= Button3_Click_1;
			}
			_Button_保存 = value;
			if (_Button_保存 != null)
			{
				((Control)_Button_保存).Click += Button3_Click_1;
			}
		}
	}

	internal virtual ListView ListView_可能BGM
	{
		[DebuggerNonUserCode]
		get
		{
			return _ListView_可能BGM;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			//IL_0016: Unknown result type (might be due to invalid IL or missing references)
			//IL_0020: Expected O, but got Unknown
			//IL_003d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0047: Expected O, but got Unknown
			if (_ListView_可能BGM != null)
			{
				_ListView_可能BGM.ItemDrag -= new ItemDragEventHandler(ListView_可能BGM_ItemDrag);
			}
			_ListView_可能BGM = value;
			if (_ListView_可能BGM != null)
			{
				_ListView_可能BGM.ItemDrag += new ItemDragEventHandler(ListView_可能BGM_ItemDrag);
			}
		}
	}

	internal virtual TextBox TextBox60
	{
		[DebuggerNonUserCode]
		get
		{
			return _TextBox60;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			//IL_0016: Unknown result type (might be due to invalid IL or missing references)
			//IL_0020: Expected O, but got Unknown
			//IL_002e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0038: Expected O, but got Unknown
			//IL_0046: Unknown result type (might be due to invalid IL or missing references)
			//IL_0050: Expected O, but got Unknown
			//IL_006d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0077: Expected O, but got Unknown
			//IL_0085: Unknown result type (might be due to invalid IL or missing references)
			//IL_008f: Expected O, but got Unknown
			//IL_009d: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a7: Expected O, but got Unknown
			if (_TextBox60 != null)
			{
				((Control)_TextBox60).DragDrop -= new DragEventHandler(TextBox60_DragDrop);
				((Control)_TextBox60).DragEnter -= new DragEventHandler(TextBox1_DragEnter);
				((Control)_TextBox60).KeyPress -= new KeyPressEventHandler(TextBox_KeyPress);
			}
			_TextBox60 = value;
			if (_TextBox60 != null)
			{
				((Control)_TextBox60).DragDrop += new DragEventHandler(TextBox60_DragDrop);
				((Control)_TextBox60).DragEnter += new DragEventHandler(TextBox1_DragEnter);
				((Control)_TextBox60).KeyPress += new KeyPressEventHandler(TextBox_KeyPress);
			}
		}
	}

	internal virtual TextBox TextBox45
	{
		[DebuggerNonUserCode]
		get
		{
			return _TextBox45;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			//IL_0016: Unknown result type (might be due to invalid IL or missing references)
			//IL_0020: Expected O, but got Unknown
			//IL_002e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0038: Expected O, but got Unknown
			//IL_0046: Unknown result type (might be due to invalid IL or missing references)
			//IL_0050: Expected O, but got Unknown
			//IL_006d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0077: Expected O, but got Unknown
			//IL_0085: Unknown result type (might be due to invalid IL or missing references)
			//IL_008f: Expected O, but got Unknown
			//IL_009d: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a7: Expected O, but got Unknown
			if (_TextBox45 != null)
			{
				((Control)_TextBox45).DragDrop -= new DragEventHandler(TextBox45_DragDrop);
				((Control)_TextBox45).DragEnter -= new DragEventHandler(TextBox1_DragEnter);
				((Control)_TextBox45).KeyPress -= new KeyPressEventHandler(TextBox_KeyPress);
			}
			_TextBox45 = value;
			if (_TextBox45 != null)
			{
				((Control)_TextBox45).DragDrop += new DragEventHandler(TextBox45_DragDrop);
				((Control)_TextBox45).DragEnter += new DragEventHandler(TextBox1_DragEnter);
				((Control)_TextBox45).KeyPress += new KeyPressEventHandler(TextBox_KeyPress);
			}
		}
	}

	internal virtual TextBox TextBox30
	{
		[DebuggerNonUserCode]
		get
		{
			return _TextBox30;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			//IL_0016: Unknown result type (might be due to invalid IL or missing references)
			//IL_0020: Expected O, but got Unknown
			//IL_002e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0038: Expected O, but got Unknown
			//IL_0046: Unknown result type (might be due to invalid IL or missing references)
			//IL_0050: Expected O, but got Unknown
			//IL_006d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0077: Expected O, but got Unknown
			//IL_0085: Unknown result type (might be due to invalid IL or missing references)
			//IL_008f: Expected O, but got Unknown
			//IL_009d: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a7: Expected O, but got Unknown
			if (_TextBox30 != null)
			{
				((Control)_TextBox30).DragDrop -= new DragEventHandler(TextBox30_DragDrop);
				((Control)_TextBox30).DragEnter -= new DragEventHandler(TextBox1_DragEnter);
				((Control)_TextBox30).KeyPress -= new KeyPressEventHandler(TextBox_KeyPress);
			}
			_TextBox30 = value;
			if (_TextBox30 != null)
			{
				((Control)_TextBox30).DragDrop += new DragEventHandler(TextBox30_DragDrop);
				((Control)_TextBox30).DragEnter += new DragEventHandler(TextBox1_DragEnter);
				((Control)_TextBox30).KeyPress += new KeyPressEventHandler(TextBox_KeyPress);
			}
		}
	}

	internal virtual TextBox TextBox15
	{
		[DebuggerNonUserCode]
		get
		{
			return _TextBox15;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			//IL_0016: Unknown result type (might be due to invalid IL or missing references)
			//IL_0020: Expected O, but got Unknown
			//IL_002e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0038: Expected O, but got Unknown
			//IL_0046: Unknown result type (might be due to invalid IL or missing references)
			//IL_0050: Expected O, but got Unknown
			//IL_006d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0077: Expected O, but got Unknown
			//IL_0085: Unknown result type (might be due to invalid IL or missing references)
			//IL_008f: Expected O, but got Unknown
			//IL_009d: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a7: Expected O, but got Unknown
			if (_TextBox15 != null)
			{
				((Control)_TextBox15).DragDrop -= new DragEventHandler(TextBox15_DragDrop);
				((Control)_TextBox15).DragEnter -= new DragEventHandler(TextBox1_DragEnter);
				((Control)_TextBox15).KeyPress -= new KeyPressEventHandler(TextBox_KeyPress);
			}
			_TextBox15 = value;
			if (_TextBox15 != null)
			{
				((Control)_TextBox15).DragDrop += new DragEventHandler(TextBox15_DragDrop);
				((Control)_TextBox15).DragEnter += new DragEventHandler(TextBox1_DragEnter);
				((Control)_TextBox15).KeyPress += new KeyPressEventHandler(TextBox_KeyPress);
			}
		}
	}

	internal virtual TextBox TextBox59
	{
		[DebuggerNonUserCode]
		get
		{
			return _TextBox59;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			//IL_0016: Unknown result type (might be due to invalid IL or missing references)
			//IL_0020: Expected O, but got Unknown
			//IL_002e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0038: Expected O, but got Unknown
			//IL_0046: Unknown result type (might be due to invalid IL or missing references)
			//IL_0050: Expected O, but got Unknown
			//IL_006d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0077: Expected O, but got Unknown
			//IL_0085: Unknown result type (might be due to invalid IL or missing references)
			//IL_008f: Expected O, but got Unknown
			//IL_009d: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a7: Expected O, but got Unknown
			if (_TextBox59 != null)
			{
				((Control)_TextBox59).DragDrop -= new DragEventHandler(TextBox59_DragDrop);
				((Control)_TextBox59).DragEnter -= new DragEventHandler(TextBox1_DragEnter);
				((Control)_TextBox59).KeyPress -= new KeyPressEventHandler(TextBox_KeyPress);
			}
			_TextBox59 = value;
			if (_TextBox59 != null)
			{
				((Control)_TextBox59).DragDrop += new DragEventHandler(TextBox59_DragDrop);
				((Control)_TextBox59).DragEnter += new DragEventHandler(TextBox1_DragEnter);
				((Control)_TextBox59).KeyPress += new KeyPressEventHandler(TextBox_KeyPress);
			}
		}
	}

	internal virtual TextBox TextBox44
	{
		[DebuggerNonUserCode]
		get
		{
			return _TextBox44;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			//IL_0016: Unknown result type (might be due to invalid IL or missing references)
			//IL_0020: Expected O, but got Unknown
			//IL_002e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0038: Expected O, but got Unknown
			//IL_0046: Unknown result type (might be due to invalid IL or missing references)
			//IL_0050: Expected O, but got Unknown
			//IL_006d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0077: Expected O, but got Unknown
			//IL_0085: Unknown result type (might be due to invalid IL or missing references)
			//IL_008f: Expected O, but got Unknown
			//IL_009d: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a7: Expected O, but got Unknown
			if (_TextBox44 != null)
			{
				((Control)_TextBox44).DragDrop -= new DragEventHandler(TextBox44_DragDrop);
				((Control)_TextBox44).DragEnter -= new DragEventHandler(TextBox1_DragEnter);
				((Control)_TextBox44).KeyPress -= new KeyPressEventHandler(TextBox_KeyPress);
			}
			_TextBox44 = value;
			if (_TextBox44 != null)
			{
				((Control)_TextBox44).DragDrop += new DragEventHandler(TextBox44_DragDrop);
				((Control)_TextBox44).DragEnter += new DragEventHandler(TextBox1_DragEnter);
				((Control)_TextBox44).KeyPress += new KeyPressEventHandler(TextBox_KeyPress);
			}
		}
	}

	internal virtual TextBox TextBox29
	{
		[DebuggerNonUserCode]
		get
		{
			return _TextBox29;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			//IL_0016: Unknown result type (might be due to invalid IL or missing references)
			//IL_0020: Expected O, but got Unknown
			//IL_002e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0038: Expected O, but got Unknown
			//IL_0046: Unknown result type (might be due to invalid IL or missing references)
			//IL_0050: Expected O, but got Unknown
			//IL_006d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0077: Expected O, but got Unknown
			//IL_0085: Unknown result type (might be due to invalid IL or missing references)
			//IL_008f: Expected O, but got Unknown
			//IL_009d: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a7: Expected O, but got Unknown
			if (_TextBox29 != null)
			{
				((Control)_TextBox29).DragDrop -= new DragEventHandler(TextBox29_DragDrop);
				((Control)_TextBox29).DragEnter -= new DragEventHandler(TextBox1_DragEnter);
				((Control)_TextBox29).KeyPress -= new KeyPressEventHandler(TextBox_KeyPress);
			}
			_TextBox29 = value;
			if (_TextBox29 != null)
			{
				((Control)_TextBox29).DragDrop += new DragEventHandler(TextBox29_DragDrop);
				((Control)_TextBox29).DragEnter += new DragEventHandler(TextBox1_DragEnter);
				((Control)_TextBox29).KeyPress += new KeyPressEventHandler(TextBox_KeyPress);
			}
		}
	}

	internal virtual TextBox TextBox14
	{
		[DebuggerNonUserCode]
		get
		{
			return _TextBox14;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			//IL_0016: Unknown result type (might be due to invalid IL or missing references)
			//IL_0020: Expected O, but got Unknown
			//IL_002e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0038: Expected O, but got Unknown
			//IL_0046: Unknown result type (might be due to invalid IL or missing references)
			//IL_0050: Expected O, but got Unknown
			//IL_006d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0077: Expected O, but got Unknown
			//IL_0085: Unknown result type (might be due to invalid IL or missing references)
			//IL_008f: Expected O, but got Unknown
			//IL_009d: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a7: Expected O, but got Unknown
			if (_TextBox14 != null)
			{
				((Control)_TextBox14).DragDrop -= new DragEventHandler(TextBox14_DragDrop);
				((Control)_TextBox14).DragEnter -= new DragEventHandler(TextBox1_DragEnter);
				((Control)_TextBox14).KeyPress -= new KeyPressEventHandler(TextBox_KeyPress);
			}
			_TextBox14 = value;
			if (_TextBox14 != null)
			{
				((Control)_TextBox14).DragDrop += new DragEventHandler(TextBox14_DragDrop);
				((Control)_TextBox14).DragEnter += new DragEventHandler(TextBox1_DragEnter);
				((Control)_TextBox14).KeyPress += new KeyPressEventHandler(TextBox_KeyPress);
			}
		}
	}

	internal virtual TextBox TextBox58
	{
		[DebuggerNonUserCode]
		get
		{
			return _TextBox58;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			//IL_0016: Unknown result type (might be due to invalid IL or missing references)
			//IL_0020: Expected O, but got Unknown
			//IL_002e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0038: Expected O, but got Unknown
			//IL_0046: Unknown result type (might be due to invalid IL or missing references)
			//IL_0050: Expected O, but got Unknown
			//IL_006d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0077: Expected O, but got Unknown
			//IL_0085: Unknown result type (might be due to invalid IL or missing references)
			//IL_008f: Expected O, but got Unknown
			//IL_009d: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a7: Expected O, but got Unknown
			if (_TextBox58 != null)
			{
				((Control)_TextBox58).DragDrop -= new DragEventHandler(TextBox58_DragDrop);
				((Control)_TextBox58).DragEnter -= new DragEventHandler(TextBox1_DragEnter);
				((Control)_TextBox58).KeyPress -= new KeyPressEventHandler(TextBox_KeyPress);
			}
			_TextBox58 = value;
			if (_TextBox58 != null)
			{
				((Control)_TextBox58).DragDrop += new DragEventHandler(TextBox58_DragDrop);
				((Control)_TextBox58).DragEnter += new DragEventHandler(TextBox1_DragEnter);
				((Control)_TextBox58).KeyPress += new KeyPressEventHandler(TextBox_KeyPress);
			}
		}
	}

	internal virtual TextBox TextBox43
	{
		[DebuggerNonUserCode]
		get
		{
			return _TextBox43;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			//IL_0016: Unknown result type (might be due to invalid IL or missing references)
			//IL_0020: Expected O, but got Unknown
			//IL_002e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0038: Expected O, but got Unknown
			//IL_0046: Unknown result type (might be due to invalid IL or missing references)
			//IL_0050: Expected O, but got Unknown
			//IL_006d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0077: Expected O, but got Unknown
			//IL_0085: Unknown result type (might be due to invalid IL or missing references)
			//IL_008f: Expected O, but got Unknown
			//IL_009d: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a7: Expected O, but got Unknown
			if (_TextBox43 != null)
			{
				((Control)_TextBox43).DragDrop -= new DragEventHandler(TextBox43_DragDrop);
				((Control)_TextBox43).DragEnter -= new DragEventHandler(TextBox1_DragEnter);
				((Control)_TextBox43).KeyPress -= new KeyPressEventHandler(TextBox_KeyPress);
			}
			_TextBox43 = value;
			if (_TextBox43 != null)
			{
				((Control)_TextBox43).DragDrop += new DragEventHandler(TextBox43_DragDrop);
				((Control)_TextBox43).DragEnter += new DragEventHandler(TextBox1_DragEnter);
				((Control)_TextBox43).KeyPress += new KeyPressEventHandler(TextBox_KeyPress);
			}
		}
	}

	internal virtual TextBox TextBox28
	{
		[DebuggerNonUserCode]
		get
		{
			return _TextBox28;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			//IL_0016: Unknown result type (might be due to invalid IL or missing references)
			//IL_0020: Expected O, but got Unknown
			//IL_002e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0038: Expected O, but got Unknown
			//IL_0046: Unknown result type (might be due to invalid IL or missing references)
			//IL_0050: Expected O, but got Unknown
			//IL_006d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0077: Expected O, but got Unknown
			//IL_0085: Unknown result type (might be due to invalid IL or missing references)
			//IL_008f: Expected O, but got Unknown
			//IL_009d: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a7: Expected O, but got Unknown
			if (_TextBox28 != null)
			{
				((Control)_TextBox28).DragDrop -= new DragEventHandler(TextBox28_DragDrop);
				((Control)_TextBox28).DragEnter -= new DragEventHandler(TextBox1_DragEnter);
				((Control)_TextBox28).KeyPress -= new KeyPressEventHandler(TextBox_KeyPress);
			}
			_TextBox28 = value;
			if (_TextBox28 != null)
			{
				((Control)_TextBox28).DragDrop += new DragEventHandler(TextBox28_DragDrop);
				((Control)_TextBox28).DragEnter += new DragEventHandler(TextBox1_DragEnter);
				((Control)_TextBox28).KeyPress += new KeyPressEventHandler(TextBox_KeyPress);
			}
		}
	}

	internal virtual TextBox TextBox13
	{
		[DebuggerNonUserCode]
		get
		{
			return _TextBox13;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			//IL_0016: Unknown result type (might be due to invalid IL or missing references)
			//IL_0020: Expected O, but got Unknown
			//IL_002e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0038: Expected O, but got Unknown
			//IL_0046: Unknown result type (might be due to invalid IL or missing references)
			//IL_0050: Expected O, but got Unknown
			//IL_006d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0077: Expected O, but got Unknown
			//IL_0085: Unknown result type (might be due to invalid IL or missing references)
			//IL_008f: Expected O, but got Unknown
			//IL_009d: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a7: Expected O, but got Unknown
			if (_TextBox13 != null)
			{
				((Control)_TextBox13).DragDrop -= new DragEventHandler(TextBox13_DragDrop);
				((Control)_TextBox13).DragEnter -= new DragEventHandler(TextBox1_DragEnter);
				((Control)_TextBox13).KeyPress -= new KeyPressEventHandler(TextBox_KeyPress);
			}
			_TextBox13 = value;
			if (_TextBox13 != null)
			{
				((Control)_TextBox13).DragDrop += new DragEventHandler(TextBox13_DragDrop);
				((Control)_TextBox13).DragEnter += new DragEventHandler(TextBox1_DragEnter);
				((Control)_TextBox13).KeyPress += new KeyPressEventHandler(TextBox_KeyPress);
			}
		}
	}

	internal virtual TextBox TextBox57
	{
		[DebuggerNonUserCode]
		get
		{
			return _TextBox57;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			//IL_0016: Unknown result type (might be due to invalid IL or missing references)
			//IL_0020: Expected O, but got Unknown
			//IL_002e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0038: Expected O, but got Unknown
			//IL_0046: Unknown result type (might be due to invalid IL or missing references)
			//IL_0050: Expected O, but got Unknown
			//IL_006d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0077: Expected O, but got Unknown
			//IL_0085: Unknown result type (might be due to invalid IL or missing references)
			//IL_008f: Expected O, but got Unknown
			//IL_009d: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a7: Expected O, but got Unknown
			if (_TextBox57 != null)
			{
				((Control)_TextBox57).DragDrop -= new DragEventHandler(TextBox57_DragDrop);
				((Control)_TextBox57).DragEnter -= new DragEventHandler(TextBox1_DragEnter);
				((Control)_TextBox57).KeyPress -= new KeyPressEventHandler(TextBox_KeyPress);
			}
			_TextBox57 = value;
			if (_TextBox57 != null)
			{
				((Control)_TextBox57).DragDrop += new DragEventHandler(TextBox57_DragDrop);
				((Control)_TextBox57).DragEnter += new DragEventHandler(TextBox1_DragEnter);
				((Control)_TextBox57).KeyPress += new KeyPressEventHandler(TextBox_KeyPress);
			}
		}
	}

	internal virtual TextBox TextBox42
	{
		[DebuggerNonUserCode]
		get
		{
			return _TextBox42;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			//IL_0016: Unknown result type (might be due to invalid IL or missing references)
			//IL_0020: Expected O, but got Unknown
			//IL_002e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0038: Expected O, but got Unknown
			//IL_0046: Unknown result type (might be due to invalid IL or missing references)
			//IL_0050: Expected O, but got Unknown
			//IL_006d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0077: Expected O, but got Unknown
			//IL_0085: Unknown result type (might be due to invalid IL or missing references)
			//IL_008f: Expected O, but got Unknown
			//IL_009d: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a7: Expected O, but got Unknown
			if (_TextBox42 != null)
			{
				((Control)_TextBox42).DragDrop -= new DragEventHandler(TextBox42_DragDrop);
				((Control)_TextBox42).DragEnter -= new DragEventHandler(TextBox1_DragEnter);
				((Control)_TextBox42).KeyPress -= new KeyPressEventHandler(TextBox_KeyPress);
			}
			_TextBox42 = value;
			if (_TextBox42 != null)
			{
				((Control)_TextBox42).DragDrop += new DragEventHandler(TextBox42_DragDrop);
				((Control)_TextBox42).DragEnter += new DragEventHandler(TextBox1_DragEnter);
				((Control)_TextBox42).KeyPress += new KeyPressEventHandler(TextBox_KeyPress);
			}
		}
	}

	internal virtual TextBox TextBox27
	{
		[DebuggerNonUserCode]
		get
		{
			return _TextBox27;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			//IL_0016: Unknown result type (might be due to invalid IL or missing references)
			//IL_0020: Expected O, but got Unknown
			//IL_002e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0038: Expected O, but got Unknown
			//IL_0046: Unknown result type (might be due to invalid IL or missing references)
			//IL_0050: Expected O, but got Unknown
			//IL_006d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0077: Expected O, but got Unknown
			//IL_0085: Unknown result type (might be due to invalid IL or missing references)
			//IL_008f: Expected O, but got Unknown
			//IL_009d: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a7: Expected O, but got Unknown
			if (_TextBox27 != null)
			{
				((Control)_TextBox27).DragDrop -= new DragEventHandler(TextBox27_DragDrop);
				((Control)_TextBox27).DragEnter -= new DragEventHandler(TextBox1_DragEnter);
				((Control)_TextBox27).KeyPress -= new KeyPressEventHandler(TextBox_KeyPress);
			}
			_TextBox27 = value;
			if (_TextBox27 != null)
			{
				((Control)_TextBox27).DragDrop += new DragEventHandler(TextBox27_DragDrop);
				((Control)_TextBox27).DragEnter += new DragEventHandler(TextBox1_DragEnter);
				((Control)_TextBox27).KeyPress += new KeyPressEventHandler(TextBox_KeyPress);
			}
		}
	}

	internal virtual TextBox TextBox12
	{
		[DebuggerNonUserCode]
		get
		{
			return _TextBox12;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			//IL_0016: Unknown result type (might be due to invalid IL or missing references)
			//IL_0020: Expected O, but got Unknown
			//IL_002e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0038: Expected O, but got Unknown
			//IL_0046: Unknown result type (might be due to invalid IL or missing references)
			//IL_0050: Expected O, but got Unknown
			//IL_006d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0077: Expected O, but got Unknown
			//IL_0085: Unknown result type (might be due to invalid IL or missing references)
			//IL_008f: Expected O, but got Unknown
			//IL_009d: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a7: Expected O, but got Unknown
			if (_TextBox12 != null)
			{
				((Control)_TextBox12).DragDrop -= new DragEventHandler(TextBox12_DragDrop);
				((Control)_TextBox12).DragEnter -= new DragEventHandler(TextBox1_DragEnter);
				((Control)_TextBox12).KeyPress -= new KeyPressEventHandler(TextBox_KeyPress);
			}
			_TextBox12 = value;
			if (_TextBox12 != null)
			{
				((Control)_TextBox12).DragDrop += new DragEventHandler(TextBox12_DragDrop);
				((Control)_TextBox12).DragEnter += new DragEventHandler(TextBox1_DragEnter);
				((Control)_TextBox12).KeyPress += new KeyPressEventHandler(TextBox_KeyPress);
			}
		}
	}

	internal virtual TextBox TextBox56
	{
		[DebuggerNonUserCode]
		get
		{
			return _TextBox56;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			//IL_0016: Unknown result type (might be due to invalid IL or missing references)
			//IL_0020: Expected O, but got Unknown
			//IL_002e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0038: Expected O, but got Unknown
			//IL_0046: Unknown result type (might be due to invalid IL or missing references)
			//IL_0050: Expected O, but got Unknown
			//IL_006d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0077: Expected O, but got Unknown
			//IL_0085: Unknown result type (might be due to invalid IL or missing references)
			//IL_008f: Expected O, but got Unknown
			//IL_009d: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a7: Expected O, but got Unknown
			if (_TextBox56 != null)
			{
				((Control)_TextBox56).DragDrop -= new DragEventHandler(TextBox56_DragDrop);
				((Control)_TextBox56).DragEnter -= new DragEventHandler(TextBox1_DragEnter);
				((Control)_TextBox56).KeyPress -= new KeyPressEventHandler(TextBox_KeyPress);
			}
			_TextBox56 = value;
			if (_TextBox56 != null)
			{
				((Control)_TextBox56).DragDrop += new DragEventHandler(TextBox56_DragDrop);
				((Control)_TextBox56).DragEnter += new DragEventHandler(TextBox1_DragEnter);
				((Control)_TextBox56).KeyPress += new KeyPressEventHandler(TextBox_KeyPress);
			}
		}
	}

	internal virtual TextBox TextBox41
	{
		[DebuggerNonUserCode]
		get
		{
			return _TextBox41;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			//IL_0016: Unknown result type (might be due to invalid IL or missing references)
			//IL_0020: Expected O, but got Unknown
			//IL_002e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0038: Expected O, but got Unknown
			//IL_0046: Unknown result type (might be due to invalid IL or missing references)
			//IL_0050: Expected O, but got Unknown
			//IL_006d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0077: Expected O, but got Unknown
			//IL_0085: Unknown result type (might be due to invalid IL or missing references)
			//IL_008f: Expected O, but got Unknown
			//IL_009d: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a7: Expected O, but got Unknown
			if (_TextBox41 != null)
			{
				((Control)_TextBox41).DragDrop -= new DragEventHandler(TextBox41_DragDrop);
				((Control)_TextBox41).DragEnter -= new DragEventHandler(TextBox1_DragEnter);
				((Control)_TextBox41).KeyPress -= new KeyPressEventHandler(TextBox_KeyPress);
			}
			_TextBox41 = value;
			if (_TextBox41 != null)
			{
				((Control)_TextBox41).DragDrop += new DragEventHandler(TextBox41_DragDrop);
				((Control)_TextBox41).DragEnter += new DragEventHandler(TextBox1_DragEnter);
				((Control)_TextBox41).KeyPress += new KeyPressEventHandler(TextBox_KeyPress);
			}
		}
	}

	internal virtual TextBox TextBox26
	{
		[DebuggerNonUserCode]
		get
		{
			return _TextBox26;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			//IL_0016: Unknown result type (might be due to invalid IL or missing references)
			//IL_0020: Expected O, but got Unknown
			//IL_002e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0038: Expected O, but got Unknown
			//IL_0046: Unknown result type (might be due to invalid IL or missing references)
			//IL_0050: Expected O, but got Unknown
			//IL_006d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0077: Expected O, but got Unknown
			//IL_0085: Unknown result type (might be due to invalid IL or missing references)
			//IL_008f: Expected O, but got Unknown
			//IL_009d: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a7: Expected O, but got Unknown
			if (_TextBox26 != null)
			{
				((Control)_TextBox26).DragDrop -= new DragEventHandler(TextBox26_DragDrop);
				((Control)_TextBox26).DragEnter -= new DragEventHandler(TextBox1_DragEnter);
				((Control)_TextBox26).KeyPress -= new KeyPressEventHandler(TextBox_KeyPress);
			}
			_TextBox26 = value;
			if (_TextBox26 != null)
			{
				((Control)_TextBox26).DragDrop += new DragEventHandler(TextBox26_DragDrop);
				((Control)_TextBox26).DragEnter += new DragEventHandler(TextBox1_DragEnter);
				((Control)_TextBox26).KeyPress += new KeyPressEventHandler(TextBox_KeyPress);
			}
		}
	}

	internal virtual TextBox TextBox11
	{
		[DebuggerNonUserCode]
		get
		{
			return _TextBox11;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			//IL_0016: Unknown result type (might be due to invalid IL or missing references)
			//IL_0020: Expected O, but got Unknown
			//IL_002e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0038: Expected O, but got Unknown
			//IL_0046: Unknown result type (might be due to invalid IL or missing references)
			//IL_0050: Expected O, but got Unknown
			//IL_006d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0077: Expected O, but got Unknown
			//IL_0085: Unknown result type (might be due to invalid IL or missing references)
			//IL_008f: Expected O, but got Unknown
			//IL_009d: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a7: Expected O, but got Unknown
			if (_TextBox11 != null)
			{
				((Control)_TextBox11).DragDrop -= new DragEventHandler(TextBox11_DragDrop);
				((Control)_TextBox11).DragEnter -= new DragEventHandler(TextBox1_DragEnter);
				((Control)_TextBox11).KeyPress -= new KeyPressEventHandler(TextBox_KeyPress);
			}
			_TextBox11 = value;
			if (_TextBox11 != null)
			{
				((Control)_TextBox11).DragDrop += new DragEventHandler(TextBox11_DragDrop);
				((Control)_TextBox11).DragEnter += new DragEventHandler(TextBox1_DragEnter);
				((Control)_TextBox11).KeyPress += new KeyPressEventHandler(TextBox_KeyPress);
			}
		}
	}

	internal virtual TextBox TextBox55
	{
		[DebuggerNonUserCode]
		get
		{
			return _TextBox55;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			//IL_0016: Unknown result type (might be due to invalid IL or missing references)
			//IL_0020: Expected O, but got Unknown
			//IL_002e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0038: Expected O, but got Unknown
			//IL_0046: Unknown result type (might be due to invalid IL or missing references)
			//IL_0050: Expected O, but got Unknown
			//IL_006d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0077: Expected O, but got Unknown
			//IL_0085: Unknown result type (might be due to invalid IL or missing references)
			//IL_008f: Expected O, but got Unknown
			//IL_009d: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a7: Expected O, but got Unknown
			if (_TextBox55 != null)
			{
				((Control)_TextBox55).DragDrop -= new DragEventHandler(TextBox55_DragDrop);
				((Control)_TextBox55).DragEnter -= new DragEventHandler(TextBox1_DragEnter);
				((Control)_TextBox55).KeyPress -= new KeyPressEventHandler(TextBox_KeyPress);
			}
			_TextBox55 = value;
			if (_TextBox55 != null)
			{
				((Control)_TextBox55).DragDrop += new DragEventHandler(TextBox55_DragDrop);
				((Control)_TextBox55).DragEnter += new DragEventHandler(TextBox1_DragEnter);
				((Control)_TextBox55).KeyPress += new KeyPressEventHandler(TextBox_KeyPress);
			}
		}
	}

	internal virtual TextBox TextBox40
	{
		[DebuggerNonUserCode]
		get
		{
			return _TextBox40;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			//IL_0016: Unknown result type (might be due to invalid IL or missing references)
			//IL_0020: Expected O, but got Unknown
			//IL_002e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0038: Expected O, but got Unknown
			//IL_0046: Unknown result type (might be due to invalid IL or missing references)
			//IL_0050: Expected O, but got Unknown
			//IL_006d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0077: Expected O, but got Unknown
			//IL_0085: Unknown result type (might be due to invalid IL or missing references)
			//IL_008f: Expected O, but got Unknown
			//IL_009d: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a7: Expected O, but got Unknown
			if (_TextBox40 != null)
			{
				((Control)_TextBox40).DragDrop -= new DragEventHandler(TextBox40_DragDrop);
				((Control)_TextBox40).DragEnter -= new DragEventHandler(TextBox1_DragEnter);
				((Control)_TextBox40).KeyPress -= new KeyPressEventHandler(TextBox_KeyPress);
			}
			_TextBox40 = value;
			if (_TextBox40 != null)
			{
				((Control)_TextBox40).DragDrop += new DragEventHandler(TextBox40_DragDrop);
				((Control)_TextBox40).DragEnter += new DragEventHandler(TextBox1_DragEnter);
				((Control)_TextBox40).KeyPress += new KeyPressEventHandler(TextBox_KeyPress);
			}
		}
	}

	internal virtual TextBox TextBox25
	{
		[DebuggerNonUserCode]
		get
		{
			return _TextBox25;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			//IL_0016: Unknown result type (might be due to invalid IL or missing references)
			//IL_0020: Expected O, but got Unknown
			//IL_002e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0038: Expected O, but got Unknown
			//IL_0046: Unknown result type (might be due to invalid IL or missing references)
			//IL_0050: Expected O, but got Unknown
			//IL_006d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0077: Expected O, but got Unknown
			//IL_0085: Unknown result type (might be due to invalid IL or missing references)
			//IL_008f: Expected O, but got Unknown
			//IL_009d: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a7: Expected O, but got Unknown
			if (_TextBox25 != null)
			{
				((Control)_TextBox25).DragDrop -= new DragEventHandler(TextBox25_DragDrop);
				((Control)_TextBox25).DragEnter -= new DragEventHandler(TextBox1_DragEnter);
				((Control)_TextBox25).KeyPress -= new KeyPressEventHandler(TextBox_KeyPress);
			}
			_TextBox25 = value;
			if (_TextBox25 != null)
			{
				((Control)_TextBox25).DragDrop += new DragEventHandler(TextBox25_DragDrop);
				((Control)_TextBox25).DragEnter += new DragEventHandler(TextBox1_DragEnter);
				((Control)_TextBox25).KeyPress += new KeyPressEventHandler(TextBox_KeyPress);
			}
		}
	}

	internal virtual TextBox TextBox10
	{
		[DebuggerNonUserCode]
		get
		{
			return _TextBox10;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			//IL_0016: Unknown result type (might be due to invalid IL or missing references)
			//IL_0020: Expected O, but got Unknown
			//IL_002e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0038: Expected O, but got Unknown
			//IL_0046: Unknown result type (might be due to invalid IL or missing references)
			//IL_0050: Expected O, but got Unknown
			//IL_006d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0077: Expected O, but got Unknown
			//IL_0085: Unknown result type (might be due to invalid IL or missing references)
			//IL_008f: Expected O, but got Unknown
			//IL_009d: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a7: Expected O, but got Unknown
			if (_TextBox10 != null)
			{
				((Control)_TextBox10).DragDrop -= new DragEventHandler(TextBox10_DragDrop);
				((Control)_TextBox10).DragEnter -= new DragEventHandler(TextBox1_DragEnter);
				((Control)_TextBox10).KeyPress -= new KeyPressEventHandler(TextBox_KeyPress);
			}
			_TextBox10 = value;
			if (_TextBox10 != null)
			{
				((Control)_TextBox10).DragDrop += new DragEventHandler(TextBox10_DragDrop);
				((Control)_TextBox10).DragEnter += new DragEventHandler(TextBox1_DragEnter);
				((Control)_TextBox10).KeyPress += new KeyPressEventHandler(TextBox_KeyPress);
			}
		}
	}

	internal virtual TextBox TextBox54
	{
		[DebuggerNonUserCode]
		get
		{
			return _TextBox54;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			//IL_0016: Unknown result type (might be due to invalid IL or missing references)
			//IL_0020: Expected O, but got Unknown
			//IL_002e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0038: Expected O, but got Unknown
			//IL_0046: Unknown result type (might be due to invalid IL or missing references)
			//IL_0050: Expected O, but got Unknown
			//IL_006d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0077: Expected O, but got Unknown
			//IL_0085: Unknown result type (might be due to invalid IL or missing references)
			//IL_008f: Expected O, but got Unknown
			//IL_009d: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a7: Expected O, but got Unknown
			if (_TextBox54 != null)
			{
				((Control)_TextBox54).DragDrop -= new DragEventHandler(TextBox54_DragDrop);
				((Control)_TextBox54).DragEnter -= new DragEventHandler(TextBox1_DragEnter);
				((Control)_TextBox54).KeyPress -= new KeyPressEventHandler(TextBox_KeyPress);
			}
			_TextBox54 = value;
			if (_TextBox54 != null)
			{
				((Control)_TextBox54).DragDrop += new DragEventHandler(TextBox54_DragDrop);
				((Control)_TextBox54).DragEnter += new DragEventHandler(TextBox1_DragEnter);
				((Control)_TextBox54).KeyPress += new KeyPressEventHandler(TextBox_KeyPress);
			}
		}
	}

	internal virtual TextBox TextBox39
	{
		[DebuggerNonUserCode]
		get
		{
			return _TextBox39;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			//IL_0016: Unknown result type (might be due to invalid IL or missing references)
			//IL_0020: Expected O, but got Unknown
			//IL_002e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0038: Expected O, but got Unknown
			//IL_0046: Unknown result type (might be due to invalid IL or missing references)
			//IL_0050: Expected O, but got Unknown
			//IL_006d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0077: Expected O, but got Unknown
			//IL_0085: Unknown result type (might be due to invalid IL or missing references)
			//IL_008f: Expected O, but got Unknown
			//IL_009d: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a7: Expected O, but got Unknown
			if (_TextBox39 != null)
			{
				((Control)_TextBox39).DragDrop -= new DragEventHandler(TextBox39_DragDrop);
				((Control)_TextBox39).DragEnter -= new DragEventHandler(TextBox1_DragEnter);
				((Control)_TextBox39).KeyPress -= new KeyPressEventHandler(TextBox_KeyPress);
			}
			_TextBox39 = value;
			if (_TextBox39 != null)
			{
				((Control)_TextBox39).DragDrop += new DragEventHandler(TextBox39_DragDrop);
				((Control)_TextBox39).DragEnter += new DragEventHandler(TextBox1_DragEnter);
				((Control)_TextBox39).KeyPress += new KeyPressEventHandler(TextBox_KeyPress);
			}
		}
	}

	internal virtual TextBox TextBox24
	{
		[DebuggerNonUserCode]
		get
		{
			return _TextBox24;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			//IL_0016: Unknown result type (might be due to invalid IL or missing references)
			//IL_0020: Expected O, but got Unknown
			//IL_002e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0038: Expected O, but got Unknown
			//IL_0046: Unknown result type (might be due to invalid IL or missing references)
			//IL_0050: Expected O, but got Unknown
			//IL_006d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0077: Expected O, but got Unknown
			//IL_0085: Unknown result type (might be due to invalid IL or missing references)
			//IL_008f: Expected O, but got Unknown
			//IL_009d: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a7: Expected O, but got Unknown
			if (_TextBox24 != null)
			{
				((Control)_TextBox24).DragDrop -= new DragEventHandler(TextBox24_DragDrop);
				((Control)_TextBox24).DragEnter -= new DragEventHandler(TextBox1_DragEnter);
				((Control)_TextBox24).KeyPress -= new KeyPressEventHandler(TextBox_KeyPress);
			}
			_TextBox24 = value;
			if (_TextBox24 != null)
			{
				((Control)_TextBox24).DragDrop += new DragEventHandler(TextBox24_DragDrop);
				((Control)_TextBox24).DragEnter += new DragEventHandler(TextBox1_DragEnter);
				((Control)_TextBox24).KeyPress += new KeyPressEventHandler(TextBox_KeyPress);
			}
		}
	}

	internal virtual TextBox TextBox9
	{
		[DebuggerNonUserCode]
		get
		{
			return _TextBox9;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			//IL_0016: Unknown result type (might be due to invalid IL or missing references)
			//IL_0020: Expected O, but got Unknown
			//IL_002e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0038: Expected O, but got Unknown
			//IL_0046: Unknown result type (might be due to invalid IL or missing references)
			//IL_0050: Expected O, but got Unknown
			//IL_006d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0077: Expected O, but got Unknown
			//IL_0085: Unknown result type (might be due to invalid IL or missing references)
			//IL_008f: Expected O, but got Unknown
			//IL_009d: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a7: Expected O, but got Unknown
			if (_TextBox9 != null)
			{
				((Control)_TextBox9).DragDrop -= new DragEventHandler(TextBox9_DragDrop);
				((Control)_TextBox9).DragEnter -= new DragEventHandler(TextBox1_DragEnter);
				((Control)_TextBox9).KeyPress -= new KeyPressEventHandler(TextBox_KeyPress);
			}
			_TextBox9 = value;
			if (_TextBox9 != null)
			{
				((Control)_TextBox9).DragDrop += new DragEventHandler(TextBox9_DragDrop);
				((Control)_TextBox9).DragEnter += new DragEventHandler(TextBox1_DragEnter);
				((Control)_TextBox9).KeyPress += new KeyPressEventHandler(TextBox_KeyPress);
			}
		}
	}

	internal virtual TextBox TextBox53
	{
		[DebuggerNonUserCode]
		get
		{
			return _TextBox53;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			//IL_0016: Unknown result type (might be due to invalid IL or missing references)
			//IL_0020: Expected O, but got Unknown
			//IL_002e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0038: Expected O, but got Unknown
			//IL_0046: Unknown result type (might be due to invalid IL or missing references)
			//IL_0050: Expected O, but got Unknown
			//IL_006d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0077: Expected O, but got Unknown
			//IL_0085: Unknown result type (might be due to invalid IL or missing references)
			//IL_008f: Expected O, but got Unknown
			//IL_009d: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a7: Expected O, but got Unknown
			if (_TextBox53 != null)
			{
				((Control)_TextBox53).DragDrop -= new DragEventHandler(TextBox53_DragDrop);
				((Control)_TextBox53).DragEnter -= new DragEventHandler(TextBox1_DragEnter);
				((Control)_TextBox53).KeyPress -= new KeyPressEventHandler(TextBox_KeyPress);
			}
			_TextBox53 = value;
			if (_TextBox53 != null)
			{
				((Control)_TextBox53).DragDrop += new DragEventHandler(TextBox53_DragDrop);
				((Control)_TextBox53).DragEnter += new DragEventHandler(TextBox1_DragEnter);
				((Control)_TextBox53).KeyPress += new KeyPressEventHandler(TextBox_KeyPress);
			}
		}
	}

	internal virtual TextBox TextBox38
	{
		[DebuggerNonUserCode]
		get
		{
			return _TextBox38;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			//IL_0016: Unknown result type (might be due to invalid IL or missing references)
			//IL_0020: Expected O, but got Unknown
			//IL_002e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0038: Expected O, but got Unknown
			//IL_0046: Unknown result type (might be due to invalid IL or missing references)
			//IL_0050: Expected O, but got Unknown
			//IL_006d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0077: Expected O, but got Unknown
			//IL_0085: Unknown result type (might be due to invalid IL or missing references)
			//IL_008f: Expected O, but got Unknown
			//IL_009d: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a7: Expected O, but got Unknown
			if (_TextBox38 != null)
			{
				((Control)_TextBox38).DragDrop -= new DragEventHandler(TextBox38_DragDrop);
				((Control)_TextBox38).DragEnter -= new DragEventHandler(TextBox1_DragEnter);
				((Control)_TextBox38).KeyPress -= new KeyPressEventHandler(TextBox_KeyPress);
			}
			_TextBox38 = value;
			if (_TextBox38 != null)
			{
				((Control)_TextBox38).DragDrop += new DragEventHandler(TextBox38_DragDrop);
				((Control)_TextBox38).DragEnter += new DragEventHandler(TextBox1_DragEnter);
				((Control)_TextBox38).KeyPress += new KeyPressEventHandler(TextBox_KeyPress);
			}
		}
	}

	internal virtual TextBox TextBox23
	{
		[DebuggerNonUserCode]
		get
		{
			return _TextBox23;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			//IL_0016: Unknown result type (might be due to invalid IL or missing references)
			//IL_0020: Expected O, but got Unknown
			//IL_002e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0038: Expected O, but got Unknown
			//IL_0046: Unknown result type (might be due to invalid IL or missing references)
			//IL_0050: Expected O, but got Unknown
			//IL_006d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0077: Expected O, but got Unknown
			//IL_0085: Unknown result type (might be due to invalid IL or missing references)
			//IL_008f: Expected O, but got Unknown
			//IL_009d: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a7: Expected O, but got Unknown
			if (_TextBox23 != null)
			{
				((Control)_TextBox23).DragDrop -= new DragEventHandler(TextBox23_DragDrop);
				((Control)_TextBox23).DragEnter -= new DragEventHandler(TextBox1_DragEnter);
				((Control)_TextBox23).KeyPress -= new KeyPressEventHandler(TextBox_KeyPress);
			}
			_TextBox23 = value;
			if (_TextBox23 != null)
			{
				((Control)_TextBox23).DragDrop += new DragEventHandler(TextBox23_DragDrop);
				((Control)_TextBox23).DragEnter += new DragEventHandler(TextBox1_DragEnter);
				((Control)_TextBox23).KeyPress += new KeyPressEventHandler(TextBox_KeyPress);
			}
		}
	}

	internal virtual TextBox TextBox8
	{
		[DebuggerNonUserCode]
		get
		{
			return _TextBox8;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			//IL_0016: Unknown result type (might be due to invalid IL or missing references)
			//IL_0020: Expected O, but got Unknown
			//IL_002e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0038: Expected O, but got Unknown
			//IL_0046: Unknown result type (might be due to invalid IL or missing references)
			//IL_0050: Expected O, but got Unknown
			//IL_006d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0077: Expected O, but got Unknown
			//IL_0085: Unknown result type (might be due to invalid IL or missing references)
			//IL_008f: Expected O, but got Unknown
			//IL_009d: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a7: Expected O, but got Unknown
			if (_TextBox8 != null)
			{
				((Control)_TextBox8).DragDrop -= new DragEventHandler(TextBox8_DragDrop);
				((Control)_TextBox8).DragEnter -= new DragEventHandler(TextBox1_DragEnter);
				((Control)_TextBox8).KeyPress -= new KeyPressEventHandler(TextBox_KeyPress);
			}
			_TextBox8 = value;
			if (_TextBox8 != null)
			{
				((Control)_TextBox8).DragDrop += new DragEventHandler(TextBox8_DragDrop);
				((Control)_TextBox8).DragEnter += new DragEventHandler(TextBox1_DragEnter);
				((Control)_TextBox8).KeyPress += new KeyPressEventHandler(TextBox_KeyPress);
			}
		}
	}

	internal virtual TextBox TextBox52
	{
		[DebuggerNonUserCode]
		get
		{
			return _TextBox52;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			//IL_0016: Unknown result type (might be due to invalid IL or missing references)
			//IL_0020: Expected O, but got Unknown
			//IL_002e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0038: Expected O, but got Unknown
			//IL_0046: Unknown result type (might be due to invalid IL or missing references)
			//IL_0050: Expected O, but got Unknown
			//IL_006d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0077: Expected O, but got Unknown
			//IL_0085: Unknown result type (might be due to invalid IL or missing references)
			//IL_008f: Expected O, but got Unknown
			//IL_009d: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a7: Expected O, but got Unknown
			if (_TextBox52 != null)
			{
				((Control)_TextBox52).DragDrop -= new DragEventHandler(TextBox52_DragDrop);
				((Control)_TextBox52).DragEnter -= new DragEventHandler(TextBox1_DragEnter);
				((Control)_TextBox52).KeyPress -= new KeyPressEventHandler(TextBox_KeyPress);
			}
			_TextBox52 = value;
			if (_TextBox52 != null)
			{
				((Control)_TextBox52).DragDrop += new DragEventHandler(TextBox52_DragDrop);
				((Control)_TextBox52).DragEnter += new DragEventHandler(TextBox1_DragEnter);
				((Control)_TextBox52).KeyPress += new KeyPressEventHandler(TextBox_KeyPress);
			}
		}
	}

	internal virtual TextBox TextBox37
	{
		[DebuggerNonUserCode]
		get
		{
			return _TextBox37;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			//IL_0016: Unknown result type (might be due to invalid IL or missing references)
			//IL_0020: Expected O, but got Unknown
			//IL_002e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0038: Expected O, but got Unknown
			//IL_0046: Unknown result type (might be due to invalid IL or missing references)
			//IL_0050: Expected O, but got Unknown
			//IL_006d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0077: Expected O, but got Unknown
			//IL_0085: Unknown result type (might be due to invalid IL or missing references)
			//IL_008f: Expected O, but got Unknown
			//IL_009d: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a7: Expected O, but got Unknown
			if (_TextBox37 != null)
			{
				((Control)_TextBox37).DragDrop -= new DragEventHandler(TextBox37_DragDrop);
				((Control)_TextBox37).DragEnter -= new DragEventHandler(TextBox1_DragEnter);
				((Control)_TextBox37).KeyPress -= new KeyPressEventHandler(TextBox_KeyPress);
			}
			_TextBox37 = value;
			if (_TextBox37 != null)
			{
				((Control)_TextBox37).DragDrop += new DragEventHandler(TextBox37_DragDrop);
				((Control)_TextBox37).DragEnter += new DragEventHandler(TextBox1_DragEnter);
				((Control)_TextBox37).KeyPress += new KeyPressEventHandler(TextBox_KeyPress);
			}
		}
	}

	internal virtual TextBox TextBox22
	{
		[DebuggerNonUserCode]
		get
		{
			return _TextBox22;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			//IL_0016: Unknown result type (might be due to invalid IL or missing references)
			//IL_0020: Expected O, but got Unknown
			//IL_002e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0038: Expected O, but got Unknown
			//IL_0046: Unknown result type (might be due to invalid IL or missing references)
			//IL_0050: Expected O, but got Unknown
			//IL_006d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0077: Expected O, but got Unknown
			//IL_0085: Unknown result type (might be due to invalid IL or missing references)
			//IL_008f: Expected O, but got Unknown
			//IL_009d: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a7: Expected O, but got Unknown
			if (_TextBox22 != null)
			{
				((Control)_TextBox22).DragDrop -= new DragEventHandler(TextBox22_DragDrop);
				((Control)_TextBox22).DragEnter -= new DragEventHandler(TextBox1_DragEnter);
				((Control)_TextBox22).KeyPress -= new KeyPressEventHandler(TextBox_KeyPress);
			}
			_TextBox22 = value;
			if (_TextBox22 != null)
			{
				((Control)_TextBox22).DragDrop += new DragEventHandler(TextBox22_DragDrop);
				((Control)_TextBox22).DragEnter += new DragEventHandler(TextBox1_DragEnter);
				((Control)_TextBox22).KeyPress += new KeyPressEventHandler(TextBox_KeyPress);
			}
		}
	}

	internal virtual TextBox TextBox7
	{
		[DebuggerNonUserCode]
		get
		{
			return _TextBox7;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			//IL_0016: Unknown result type (might be due to invalid IL or missing references)
			//IL_0020: Expected O, but got Unknown
			//IL_002e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0038: Expected O, but got Unknown
			//IL_0046: Unknown result type (might be due to invalid IL or missing references)
			//IL_0050: Expected O, but got Unknown
			//IL_006d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0077: Expected O, but got Unknown
			//IL_0085: Unknown result type (might be due to invalid IL or missing references)
			//IL_008f: Expected O, but got Unknown
			//IL_009d: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a7: Expected O, but got Unknown
			if (_TextBox7 != null)
			{
				((Control)_TextBox7).DragDrop -= new DragEventHandler(TextBox7_DragDrop);
				((Control)_TextBox7).DragEnter -= new DragEventHandler(TextBox1_DragEnter);
				((Control)_TextBox7).KeyPress -= new KeyPressEventHandler(TextBox_KeyPress);
			}
			_TextBox7 = value;
			if (_TextBox7 != null)
			{
				((Control)_TextBox7).DragDrop += new DragEventHandler(TextBox7_DragDrop);
				((Control)_TextBox7).DragEnter += new DragEventHandler(TextBox1_DragEnter);
				((Control)_TextBox7).KeyPress += new KeyPressEventHandler(TextBox_KeyPress);
			}
		}
	}

	internal virtual TextBox TextBox51
	{
		[DebuggerNonUserCode]
		get
		{
			return _TextBox51;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			//IL_0016: Unknown result type (might be due to invalid IL or missing references)
			//IL_0020: Expected O, but got Unknown
			//IL_002e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0038: Expected O, but got Unknown
			//IL_0046: Unknown result type (might be due to invalid IL or missing references)
			//IL_0050: Expected O, but got Unknown
			//IL_006d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0077: Expected O, but got Unknown
			//IL_0085: Unknown result type (might be due to invalid IL or missing references)
			//IL_008f: Expected O, but got Unknown
			//IL_009d: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a7: Expected O, but got Unknown
			if (_TextBox51 != null)
			{
				((Control)_TextBox51).DragDrop -= new DragEventHandler(TextBox51_DragDrop);
				((Control)_TextBox51).DragEnter -= new DragEventHandler(TextBox1_DragEnter);
				((Control)_TextBox51).KeyPress -= new KeyPressEventHandler(TextBox_KeyPress);
			}
			_TextBox51 = value;
			if (_TextBox51 != null)
			{
				((Control)_TextBox51).DragDrop += new DragEventHandler(TextBox51_DragDrop);
				((Control)_TextBox51).DragEnter += new DragEventHandler(TextBox1_DragEnter);
				((Control)_TextBox51).KeyPress += new KeyPressEventHandler(TextBox_KeyPress);
			}
		}
	}

	internal virtual TextBox TextBox36
	{
		[DebuggerNonUserCode]
		get
		{
			return _TextBox36;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			//IL_0016: Unknown result type (might be due to invalid IL or missing references)
			//IL_0020: Expected O, but got Unknown
			//IL_002e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0038: Expected O, but got Unknown
			//IL_0046: Unknown result type (might be due to invalid IL or missing references)
			//IL_0050: Expected O, but got Unknown
			//IL_006d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0077: Expected O, but got Unknown
			//IL_0085: Unknown result type (might be due to invalid IL or missing references)
			//IL_008f: Expected O, but got Unknown
			//IL_009d: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a7: Expected O, but got Unknown
			if (_TextBox36 != null)
			{
				((Control)_TextBox36).DragDrop -= new DragEventHandler(TextBox36_DragDrop);
				((Control)_TextBox36).DragEnter -= new DragEventHandler(TextBox1_DragEnter);
				((Control)_TextBox36).KeyPress -= new KeyPressEventHandler(TextBox_KeyPress);
			}
			_TextBox36 = value;
			if (_TextBox36 != null)
			{
				((Control)_TextBox36).DragDrop += new DragEventHandler(TextBox36_DragDrop);
				((Control)_TextBox36).DragEnter += new DragEventHandler(TextBox1_DragEnter);
				((Control)_TextBox36).KeyPress += new KeyPressEventHandler(TextBox_KeyPress);
			}
		}
	}

	internal virtual TextBox TextBox21
	{
		[DebuggerNonUserCode]
		get
		{
			return _TextBox21;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			//IL_0016: Unknown result type (might be due to invalid IL or missing references)
			//IL_0020: Expected O, but got Unknown
			//IL_002e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0038: Expected O, but got Unknown
			//IL_0046: Unknown result type (might be due to invalid IL or missing references)
			//IL_0050: Expected O, but got Unknown
			//IL_006d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0077: Expected O, but got Unknown
			//IL_0085: Unknown result type (might be due to invalid IL or missing references)
			//IL_008f: Expected O, but got Unknown
			//IL_009d: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a7: Expected O, but got Unknown
			if (_TextBox21 != null)
			{
				((Control)_TextBox21).DragDrop -= new DragEventHandler(TextBox21_DragDrop);
				((Control)_TextBox21).DragEnter -= new DragEventHandler(TextBox1_DragEnter);
				((Control)_TextBox21).KeyPress -= new KeyPressEventHandler(TextBox_KeyPress);
			}
			_TextBox21 = value;
			if (_TextBox21 != null)
			{
				((Control)_TextBox21).DragDrop += new DragEventHandler(TextBox21_DragDrop);
				((Control)_TextBox21).DragEnter += new DragEventHandler(TextBox1_DragEnter);
				((Control)_TextBox21).KeyPress += new KeyPressEventHandler(TextBox_KeyPress);
			}
		}
	}

	internal virtual TextBox TextBox6
	{
		[DebuggerNonUserCode]
		get
		{
			return _TextBox6;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			//IL_0016: Unknown result type (might be due to invalid IL or missing references)
			//IL_0020: Expected O, but got Unknown
			//IL_002e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0038: Expected O, but got Unknown
			//IL_0046: Unknown result type (might be due to invalid IL or missing references)
			//IL_0050: Expected O, but got Unknown
			//IL_006d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0077: Expected O, but got Unknown
			//IL_0085: Unknown result type (might be due to invalid IL or missing references)
			//IL_008f: Expected O, but got Unknown
			//IL_009d: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a7: Expected O, but got Unknown
			if (_TextBox6 != null)
			{
				((Control)_TextBox6).DragDrop -= new DragEventHandler(TextBox6_DragDrop);
				((Control)_TextBox6).DragEnter -= new DragEventHandler(TextBox1_DragEnter);
				((Control)_TextBox6).KeyPress -= new KeyPressEventHandler(TextBox_KeyPress);
			}
			_TextBox6 = value;
			if (_TextBox6 != null)
			{
				((Control)_TextBox6).DragDrop += new DragEventHandler(TextBox6_DragDrop);
				((Control)_TextBox6).DragEnter += new DragEventHandler(TextBox1_DragEnter);
				((Control)_TextBox6).KeyPress += new KeyPressEventHandler(TextBox_KeyPress);
			}
		}
	}

	internal virtual TextBox TextBox50
	{
		[DebuggerNonUserCode]
		get
		{
			return _TextBox50;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			//IL_0016: Unknown result type (might be due to invalid IL or missing references)
			//IL_0020: Expected O, but got Unknown
			//IL_002e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0038: Expected O, but got Unknown
			//IL_0046: Unknown result type (might be due to invalid IL or missing references)
			//IL_0050: Expected O, but got Unknown
			//IL_006d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0077: Expected O, but got Unknown
			//IL_0085: Unknown result type (might be due to invalid IL or missing references)
			//IL_008f: Expected O, but got Unknown
			//IL_009d: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a7: Expected O, but got Unknown
			if (_TextBox50 != null)
			{
				((Control)_TextBox50).DragDrop -= new DragEventHandler(TextBox50_DragDrop);
				((Control)_TextBox50).DragEnter -= new DragEventHandler(TextBox1_DragEnter);
				((Control)_TextBox50).KeyPress -= new KeyPressEventHandler(TextBox_KeyPress);
			}
			_TextBox50 = value;
			if (_TextBox50 != null)
			{
				((Control)_TextBox50).DragDrop += new DragEventHandler(TextBox50_DragDrop);
				((Control)_TextBox50).DragEnter += new DragEventHandler(TextBox1_DragEnter);
				((Control)_TextBox50).KeyPress += new KeyPressEventHandler(TextBox_KeyPress);
			}
		}
	}

	internal virtual TextBox TextBox35
	{
		[DebuggerNonUserCode]
		get
		{
			return _TextBox35;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			//IL_0016: Unknown result type (might be due to invalid IL or missing references)
			//IL_0020: Expected O, but got Unknown
			//IL_002e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0038: Expected O, but got Unknown
			//IL_0046: Unknown result type (might be due to invalid IL or missing references)
			//IL_0050: Expected O, but got Unknown
			//IL_006d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0077: Expected O, but got Unknown
			//IL_0085: Unknown result type (might be due to invalid IL or missing references)
			//IL_008f: Expected O, but got Unknown
			//IL_009d: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a7: Expected O, but got Unknown
			if (_TextBox35 != null)
			{
				((Control)_TextBox35).DragDrop -= new DragEventHandler(TextBox35_DragDrop);
				((Control)_TextBox35).DragEnter -= new DragEventHandler(TextBox1_DragEnter);
				((Control)_TextBox35).KeyPress -= new KeyPressEventHandler(TextBox_KeyPress);
			}
			_TextBox35 = value;
			if (_TextBox35 != null)
			{
				((Control)_TextBox35).DragDrop += new DragEventHandler(TextBox35_DragDrop);
				((Control)_TextBox35).DragEnter += new DragEventHandler(TextBox1_DragEnter);
				((Control)_TextBox35).KeyPress += new KeyPressEventHandler(TextBox_KeyPress);
			}
		}
	}

	internal virtual TextBox TextBox20
	{
		[DebuggerNonUserCode]
		get
		{
			return _TextBox20;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			//IL_0016: Unknown result type (might be due to invalid IL or missing references)
			//IL_0020: Expected O, but got Unknown
			//IL_002e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0038: Expected O, but got Unknown
			//IL_0046: Unknown result type (might be due to invalid IL or missing references)
			//IL_0050: Expected O, but got Unknown
			//IL_006d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0077: Expected O, but got Unknown
			//IL_0085: Unknown result type (might be due to invalid IL or missing references)
			//IL_008f: Expected O, but got Unknown
			//IL_009d: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a7: Expected O, but got Unknown
			if (_TextBox20 != null)
			{
				((Control)_TextBox20).DragDrop -= new DragEventHandler(TextBox20_DragDrop);
				((Control)_TextBox20).DragEnter -= new DragEventHandler(TextBox1_DragEnter);
				((Control)_TextBox20).KeyPress -= new KeyPressEventHandler(TextBox_KeyPress);
			}
			_TextBox20 = value;
			if (_TextBox20 != null)
			{
				((Control)_TextBox20).DragDrop += new DragEventHandler(TextBox20_DragDrop);
				((Control)_TextBox20).DragEnter += new DragEventHandler(TextBox1_DragEnter);
				((Control)_TextBox20).KeyPress += new KeyPressEventHandler(TextBox_KeyPress);
			}
		}
	}

	internal virtual TextBox TextBox5
	{
		[DebuggerNonUserCode]
		get
		{
			return _TextBox5;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			//IL_0016: Unknown result type (might be due to invalid IL or missing references)
			//IL_0020: Expected O, but got Unknown
			//IL_002e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0038: Expected O, but got Unknown
			//IL_0046: Unknown result type (might be due to invalid IL or missing references)
			//IL_0050: Expected O, but got Unknown
			//IL_006d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0077: Expected O, but got Unknown
			//IL_0085: Unknown result type (might be due to invalid IL or missing references)
			//IL_008f: Expected O, but got Unknown
			//IL_009d: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a7: Expected O, but got Unknown
			if (_TextBox5 != null)
			{
				((Control)_TextBox5).DragDrop -= new DragEventHandler(TextBox5_DragDrop);
				((Control)_TextBox5).DragEnter -= new DragEventHandler(TextBox1_DragEnter);
				((Control)_TextBox5).KeyPress -= new KeyPressEventHandler(TextBox_KeyPress);
			}
			_TextBox5 = value;
			if (_TextBox5 != null)
			{
				((Control)_TextBox5).DragDrop += new DragEventHandler(TextBox5_DragDrop);
				((Control)_TextBox5).DragEnter += new DragEventHandler(TextBox1_DragEnter);
				((Control)_TextBox5).KeyPress += new KeyPressEventHandler(TextBox_KeyPress);
			}
		}
	}

	internal virtual TextBox TextBox49
	{
		[DebuggerNonUserCode]
		get
		{
			return _TextBox49;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			//IL_0016: Unknown result type (might be due to invalid IL or missing references)
			//IL_0020: Expected O, but got Unknown
			//IL_002e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0038: Expected O, but got Unknown
			//IL_0046: Unknown result type (might be due to invalid IL or missing references)
			//IL_0050: Expected O, but got Unknown
			//IL_006d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0077: Expected O, but got Unknown
			//IL_0085: Unknown result type (might be due to invalid IL or missing references)
			//IL_008f: Expected O, but got Unknown
			//IL_009d: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a7: Expected O, but got Unknown
			if (_TextBox49 != null)
			{
				((Control)_TextBox49).DragDrop -= new DragEventHandler(TextBox49_DragDrop);
				((Control)_TextBox49).DragEnter -= new DragEventHandler(TextBox1_DragEnter);
				((Control)_TextBox49).KeyPress -= new KeyPressEventHandler(TextBox_KeyPress);
			}
			_TextBox49 = value;
			if (_TextBox49 != null)
			{
				((Control)_TextBox49).DragDrop += new DragEventHandler(TextBox49_DragDrop);
				((Control)_TextBox49).DragEnter += new DragEventHandler(TextBox1_DragEnter);
				((Control)_TextBox49).KeyPress += new KeyPressEventHandler(TextBox_KeyPress);
			}
		}
	}

	internal virtual TextBox TextBox34
	{
		[DebuggerNonUserCode]
		get
		{
			return _TextBox34;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			//IL_0016: Unknown result type (might be due to invalid IL or missing references)
			//IL_0020: Expected O, but got Unknown
			//IL_002e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0038: Expected O, but got Unknown
			//IL_0046: Unknown result type (might be due to invalid IL or missing references)
			//IL_0050: Expected O, but got Unknown
			//IL_006d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0077: Expected O, but got Unknown
			//IL_0085: Unknown result type (might be due to invalid IL or missing references)
			//IL_008f: Expected O, but got Unknown
			//IL_009d: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a7: Expected O, but got Unknown
			if (_TextBox34 != null)
			{
				((Control)_TextBox34).DragDrop -= new DragEventHandler(TextBox34_DragDrop);
				((Control)_TextBox34).DragEnter -= new DragEventHandler(TextBox1_DragEnter);
				((Control)_TextBox34).KeyPress -= new KeyPressEventHandler(TextBox_KeyPress);
			}
			_TextBox34 = value;
			if (_TextBox34 != null)
			{
				((Control)_TextBox34).DragDrop += new DragEventHandler(TextBox34_DragDrop);
				((Control)_TextBox34).DragEnter += new DragEventHandler(TextBox1_DragEnter);
				((Control)_TextBox34).KeyPress += new KeyPressEventHandler(TextBox_KeyPress);
			}
		}
	}

	internal virtual TextBox TextBox19
	{
		[DebuggerNonUserCode]
		get
		{
			return _TextBox19;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			//IL_0016: Unknown result type (might be due to invalid IL or missing references)
			//IL_0020: Expected O, but got Unknown
			//IL_002e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0038: Expected O, but got Unknown
			//IL_0046: Unknown result type (might be due to invalid IL or missing references)
			//IL_0050: Expected O, but got Unknown
			//IL_006d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0077: Expected O, but got Unknown
			//IL_0085: Unknown result type (might be due to invalid IL or missing references)
			//IL_008f: Expected O, but got Unknown
			//IL_009d: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a7: Expected O, but got Unknown
			if (_TextBox19 != null)
			{
				((Control)_TextBox19).DragDrop -= new DragEventHandler(TextBox19_DragDrop);
				((Control)_TextBox19).DragEnter -= new DragEventHandler(TextBox1_DragEnter);
				((Control)_TextBox19).KeyPress -= new KeyPressEventHandler(TextBox_KeyPress);
			}
			_TextBox19 = value;
			if (_TextBox19 != null)
			{
				((Control)_TextBox19).DragDrop += new DragEventHandler(TextBox19_DragDrop);
				((Control)_TextBox19).DragEnter += new DragEventHandler(TextBox1_DragEnter);
				((Control)_TextBox19).KeyPress += new KeyPressEventHandler(TextBox_KeyPress);
			}
		}
	}

	internal virtual TextBox TextBox4
	{
		[DebuggerNonUserCode]
		get
		{
			return _TextBox4;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			//IL_0016: Unknown result type (might be due to invalid IL or missing references)
			//IL_0020: Expected O, but got Unknown
			//IL_002e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0038: Expected O, but got Unknown
			//IL_0046: Unknown result type (might be due to invalid IL or missing references)
			//IL_0050: Expected O, but got Unknown
			//IL_006d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0077: Expected O, but got Unknown
			//IL_0085: Unknown result type (might be due to invalid IL or missing references)
			//IL_008f: Expected O, but got Unknown
			//IL_009d: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a7: Expected O, but got Unknown
			if (_TextBox4 != null)
			{
				((Control)_TextBox4).DragDrop -= new DragEventHandler(TextBox4_DragDrop);
				((Control)_TextBox4).DragEnter -= new DragEventHandler(TextBox1_DragEnter);
				((Control)_TextBox4).KeyPress -= new KeyPressEventHandler(TextBox_KeyPress);
			}
			_TextBox4 = value;
			if (_TextBox4 != null)
			{
				((Control)_TextBox4).DragDrop += new DragEventHandler(TextBox4_DragDrop);
				((Control)_TextBox4).DragEnter += new DragEventHandler(TextBox1_DragEnter);
				((Control)_TextBox4).KeyPress += new KeyPressEventHandler(TextBox_KeyPress);
			}
		}
	}

	internal virtual TextBox TextBox48
	{
		[DebuggerNonUserCode]
		get
		{
			return _TextBox48;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			//IL_0016: Unknown result type (might be due to invalid IL or missing references)
			//IL_0020: Expected O, but got Unknown
			//IL_002e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0038: Expected O, but got Unknown
			//IL_0046: Unknown result type (might be due to invalid IL or missing references)
			//IL_0050: Expected O, but got Unknown
			//IL_006d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0077: Expected O, but got Unknown
			//IL_0085: Unknown result type (might be due to invalid IL or missing references)
			//IL_008f: Expected O, but got Unknown
			//IL_009d: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a7: Expected O, but got Unknown
			if (_TextBox48 != null)
			{
				((Control)_TextBox48).DragDrop -= new DragEventHandler(TextBox48_DragDrop);
				((Control)_TextBox48).DragEnter -= new DragEventHandler(TextBox1_DragEnter);
				((Control)_TextBox48).KeyPress -= new KeyPressEventHandler(TextBox_KeyPress);
			}
			_TextBox48 = value;
			if (_TextBox48 != null)
			{
				((Control)_TextBox48).DragDrop += new DragEventHandler(TextBox48_DragDrop);
				((Control)_TextBox48).DragEnter += new DragEventHandler(TextBox1_DragEnter);
				((Control)_TextBox48).KeyPress += new KeyPressEventHandler(TextBox_KeyPress);
			}
		}
	}

	internal virtual TextBox TextBox33
	{
		[DebuggerNonUserCode]
		get
		{
			return _TextBox33;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			//IL_0016: Unknown result type (might be due to invalid IL or missing references)
			//IL_0020: Expected O, but got Unknown
			//IL_002e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0038: Expected O, but got Unknown
			//IL_0046: Unknown result type (might be due to invalid IL or missing references)
			//IL_0050: Expected O, but got Unknown
			//IL_006d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0077: Expected O, but got Unknown
			//IL_0085: Unknown result type (might be due to invalid IL or missing references)
			//IL_008f: Expected O, but got Unknown
			//IL_009d: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a7: Expected O, but got Unknown
			if (_TextBox33 != null)
			{
				((Control)_TextBox33).DragDrop -= new DragEventHandler(TextBox33_DragDrop);
				((Control)_TextBox33).DragEnter -= new DragEventHandler(TextBox1_DragEnter);
				((Control)_TextBox33).KeyPress -= new KeyPressEventHandler(TextBox_KeyPress);
			}
			_TextBox33 = value;
			if (_TextBox33 != null)
			{
				((Control)_TextBox33).DragDrop += new DragEventHandler(TextBox33_DragDrop);
				((Control)_TextBox33).DragEnter += new DragEventHandler(TextBox1_DragEnter);
				((Control)_TextBox33).KeyPress += new KeyPressEventHandler(TextBox_KeyPress);
			}
		}
	}

	internal virtual TextBox TextBox18
	{
		[DebuggerNonUserCode]
		get
		{
			return _TextBox18;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			//IL_0016: Unknown result type (might be due to invalid IL or missing references)
			//IL_0020: Expected O, but got Unknown
			//IL_002e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0038: Expected O, but got Unknown
			//IL_0046: Unknown result type (might be due to invalid IL or missing references)
			//IL_0050: Expected O, but got Unknown
			//IL_006d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0077: Expected O, but got Unknown
			//IL_0085: Unknown result type (might be due to invalid IL or missing references)
			//IL_008f: Expected O, but got Unknown
			//IL_009d: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a7: Expected O, but got Unknown
			if (_TextBox18 != null)
			{
				((Control)_TextBox18).DragDrop -= new DragEventHandler(TextBox18_DragDrop);
				((Control)_TextBox18).DragEnter -= new DragEventHandler(TextBox1_DragEnter);
				((Control)_TextBox18).KeyPress -= new KeyPressEventHandler(TextBox_KeyPress);
			}
			_TextBox18 = value;
			if (_TextBox18 != null)
			{
				((Control)_TextBox18).DragDrop += new DragEventHandler(TextBox18_DragDrop);
				((Control)_TextBox18).DragEnter += new DragEventHandler(TextBox1_DragEnter);
				((Control)_TextBox18).KeyPress += new KeyPressEventHandler(TextBox_KeyPress);
			}
		}
	}

	internal virtual TextBox TextBox3
	{
		[DebuggerNonUserCode]
		get
		{
			return _TextBox3;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			//IL_0016: Unknown result type (might be due to invalid IL or missing references)
			//IL_0020: Expected O, but got Unknown
			//IL_002e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0038: Expected O, but got Unknown
			//IL_0046: Unknown result type (might be due to invalid IL or missing references)
			//IL_0050: Expected O, but got Unknown
			//IL_006d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0077: Expected O, but got Unknown
			//IL_0085: Unknown result type (might be due to invalid IL or missing references)
			//IL_008f: Expected O, but got Unknown
			//IL_009d: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a7: Expected O, but got Unknown
			if (_TextBox3 != null)
			{
				((Control)_TextBox3).DragDrop -= new DragEventHandler(TextBox3_DragDrop);
				((Control)_TextBox3).DragEnter -= new DragEventHandler(TextBox1_DragEnter);
				((Control)_TextBox3).KeyPress -= new KeyPressEventHandler(TextBox_KeyPress);
			}
			_TextBox3 = value;
			if (_TextBox3 != null)
			{
				((Control)_TextBox3).DragDrop += new DragEventHandler(TextBox3_DragDrop);
				((Control)_TextBox3).DragEnter += new DragEventHandler(TextBox1_DragEnter);
				((Control)_TextBox3).KeyPress += new KeyPressEventHandler(TextBox_KeyPress);
			}
		}
	}

	internal virtual TextBox TextBox47
	{
		[DebuggerNonUserCode]
		get
		{
			return _TextBox47;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			//IL_0016: Unknown result type (might be due to invalid IL or missing references)
			//IL_0020: Expected O, but got Unknown
			//IL_002e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0038: Expected O, but got Unknown
			//IL_0046: Unknown result type (might be due to invalid IL or missing references)
			//IL_0050: Expected O, but got Unknown
			//IL_006d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0077: Expected O, but got Unknown
			//IL_0085: Unknown result type (might be due to invalid IL or missing references)
			//IL_008f: Expected O, but got Unknown
			//IL_009d: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a7: Expected O, but got Unknown
			if (_TextBox47 != null)
			{
				((Control)_TextBox47).DragDrop -= new DragEventHandler(TextBox47_DragDrop);
				((Control)_TextBox47).DragEnter -= new DragEventHandler(TextBox1_DragEnter);
				((Control)_TextBox47).KeyPress -= new KeyPressEventHandler(TextBox_KeyPress);
			}
			_TextBox47 = value;
			if (_TextBox47 != null)
			{
				((Control)_TextBox47).DragDrop += new DragEventHandler(TextBox47_DragDrop);
				((Control)_TextBox47).DragEnter += new DragEventHandler(TextBox1_DragEnter);
				((Control)_TextBox47).KeyPress += new KeyPressEventHandler(TextBox_KeyPress);
			}
		}
	}

	internal virtual TextBox TextBox32
	{
		[DebuggerNonUserCode]
		get
		{
			return _TextBox32;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			//IL_0016: Unknown result type (might be due to invalid IL or missing references)
			//IL_0020: Expected O, but got Unknown
			//IL_002e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0038: Expected O, but got Unknown
			//IL_0046: Unknown result type (might be due to invalid IL or missing references)
			//IL_0050: Expected O, but got Unknown
			//IL_006d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0077: Expected O, but got Unknown
			//IL_0085: Unknown result type (might be due to invalid IL or missing references)
			//IL_008f: Expected O, but got Unknown
			//IL_009d: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a7: Expected O, but got Unknown
			if (_TextBox32 != null)
			{
				((Control)_TextBox32).DragDrop -= new DragEventHandler(TextBox32_DragDrop);
				((Control)_TextBox32).DragEnter -= new DragEventHandler(TextBox1_DragEnter);
				((Control)_TextBox32).KeyPress -= new KeyPressEventHandler(TextBox_KeyPress);
			}
			_TextBox32 = value;
			if (_TextBox32 != null)
			{
				((Control)_TextBox32).DragDrop += new DragEventHandler(TextBox32_DragDrop);
				((Control)_TextBox32).DragEnter += new DragEventHandler(TextBox1_DragEnter);
				((Control)_TextBox32).KeyPress += new KeyPressEventHandler(TextBox_KeyPress);
			}
		}
	}

	internal virtual TextBox TextBox17
	{
		[DebuggerNonUserCode]
		get
		{
			return _TextBox17;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			//IL_0016: Unknown result type (might be due to invalid IL or missing references)
			//IL_0020: Expected O, but got Unknown
			//IL_002e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0038: Expected O, but got Unknown
			//IL_0046: Unknown result type (might be due to invalid IL or missing references)
			//IL_0050: Expected O, but got Unknown
			//IL_006d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0077: Expected O, but got Unknown
			//IL_0085: Unknown result type (might be due to invalid IL or missing references)
			//IL_008f: Expected O, but got Unknown
			//IL_009d: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a7: Expected O, but got Unknown
			if (_TextBox17 != null)
			{
				((Control)_TextBox17).DragDrop -= new DragEventHandler(TextBox17_DragDrop);
				((Control)_TextBox17).DragEnter -= new DragEventHandler(TextBox1_DragEnter);
				((Control)_TextBox17).KeyPress -= new KeyPressEventHandler(TextBox_KeyPress);
			}
			_TextBox17 = value;
			if (_TextBox17 != null)
			{
				((Control)_TextBox17).DragDrop += new DragEventHandler(TextBox17_DragDrop);
				((Control)_TextBox17).DragEnter += new DragEventHandler(TextBox1_DragEnter);
				((Control)_TextBox17).KeyPress += new KeyPressEventHandler(TextBox_KeyPress);
			}
		}
	}

	internal virtual TextBox TextBox2
	{
		[DebuggerNonUserCode]
		get
		{
			return _TextBox2;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			//IL_0016: Unknown result type (might be due to invalid IL or missing references)
			//IL_0020: Expected O, but got Unknown
			//IL_002e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0038: Expected O, but got Unknown
			//IL_0046: Unknown result type (might be due to invalid IL or missing references)
			//IL_0050: Expected O, but got Unknown
			//IL_006d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0077: Expected O, but got Unknown
			//IL_0085: Unknown result type (might be due to invalid IL or missing references)
			//IL_008f: Expected O, but got Unknown
			//IL_009d: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a7: Expected O, but got Unknown
			if (_TextBox2 != null)
			{
				((Control)_TextBox2).DragDrop -= new DragEventHandler(TextBox2_DragDrop);
				((Control)_TextBox2).DragEnter -= new DragEventHandler(TextBox1_DragEnter);
				((Control)_TextBox2).KeyPress -= new KeyPressEventHandler(TextBox_KeyPress);
			}
			_TextBox2 = value;
			if (_TextBox2 != null)
			{
				((Control)_TextBox2).DragDrop += new DragEventHandler(TextBox2_DragDrop);
				((Control)_TextBox2).DragEnter += new DragEventHandler(TextBox1_DragEnter);
				((Control)_TextBox2).KeyPress += new KeyPressEventHandler(TextBox_KeyPress);
			}
		}
	}

	internal virtual TextBox TextBox46
	{
		[DebuggerNonUserCode]
		get
		{
			return _TextBox46;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			//IL_0016: Unknown result type (might be due to invalid IL or missing references)
			//IL_0020: Expected O, but got Unknown
			//IL_002e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0038: Expected O, but got Unknown
			//IL_0046: Unknown result type (might be due to invalid IL or missing references)
			//IL_0050: Expected O, but got Unknown
			//IL_006d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0077: Expected O, but got Unknown
			//IL_0085: Unknown result type (might be due to invalid IL or missing references)
			//IL_008f: Expected O, but got Unknown
			//IL_009d: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a7: Expected O, but got Unknown
			if (_TextBox46 != null)
			{
				((Control)_TextBox46).DragDrop -= new DragEventHandler(TextBox46_DragDrop);
				((Control)_TextBox46).DragEnter -= new DragEventHandler(TextBox1_DragEnter);
				((Control)_TextBox46).KeyPress -= new KeyPressEventHandler(TextBox_KeyPress);
			}
			_TextBox46 = value;
			if (_TextBox46 != null)
			{
				((Control)_TextBox46).DragDrop += new DragEventHandler(TextBox46_DragDrop);
				((Control)_TextBox46).DragEnter += new DragEventHandler(TextBox1_DragEnter);
				((Control)_TextBox46).KeyPress += new KeyPressEventHandler(TextBox_KeyPress);
			}
		}
	}

	internal virtual TextBox TextBox31
	{
		[DebuggerNonUserCode]
		get
		{
			return _TextBox31;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			//IL_0016: Unknown result type (might be due to invalid IL or missing references)
			//IL_0020: Expected O, but got Unknown
			//IL_002e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0038: Expected O, but got Unknown
			//IL_0046: Unknown result type (might be due to invalid IL or missing references)
			//IL_0050: Expected O, but got Unknown
			//IL_006d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0077: Expected O, but got Unknown
			//IL_0085: Unknown result type (might be due to invalid IL or missing references)
			//IL_008f: Expected O, but got Unknown
			//IL_009d: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a7: Expected O, but got Unknown
			if (_TextBox31 != null)
			{
				((Control)_TextBox31).DragDrop -= new DragEventHandler(TextBox31_DragDrop);
				((Control)_TextBox31).DragEnter -= new DragEventHandler(TextBox1_DragEnter);
				((Control)_TextBox31).KeyPress -= new KeyPressEventHandler(TextBox_KeyPress);
			}
			_TextBox31 = value;
			if (_TextBox31 != null)
			{
				((Control)_TextBox31).DragDrop += new DragEventHandler(TextBox31_DragDrop);
				((Control)_TextBox31).DragEnter += new DragEventHandler(TextBox1_DragEnter);
				((Control)_TextBox31).KeyPress += new KeyPressEventHandler(TextBox_KeyPress);
			}
		}
	}

	internal virtual TextBox TextBox16
	{
		[DebuggerNonUserCode]
		get
		{
			return _TextBox16;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			//IL_0016: Unknown result type (might be due to invalid IL or missing references)
			//IL_0020: Expected O, but got Unknown
			//IL_002e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0038: Expected O, but got Unknown
			//IL_0046: Unknown result type (might be due to invalid IL or missing references)
			//IL_0050: Expected O, but got Unknown
			//IL_006d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0077: Expected O, but got Unknown
			//IL_0085: Unknown result type (might be due to invalid IL or missing references)
			//IL_008f: Expected O, but got Unknown
			//IL_009d: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a7: Expected O, but got Unknown
			if (_TextBox16 != null)
			{
				((Control)_TextBox16).DragDrop -= new DragEventHandler(TextBox16_DragDrop);
				((Control)_TextBox16).DragEnter -= new DragEventHandler(TextBox1_DragEnter);
				((Control)_TextBox16).KeyPress -= new KeyPressEventHandler(TextBox_KeyPress);
			}
			_TextBox16 = value;
			if (_TextBox16 != null)
			{
				((Control)_TextBox16).DragDrop += new DragEventHandler(TextBox16_DragDrop);
				((Control)_TextBox16).DragEnter += new DragEventHandler(TextBox1_DragEnter);
				((Control)_TextBox16).KeyPress += new KeyPressEventHandler(TextBox_KeyPress);
			}
		}
	}

	internal virtual TextBox TextBox1
	{
		[DebuggerNonUserCode]
		get
		{
			return _TextBox1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			//IL_0016: Unknown result type (might be due to invalid IL or missing references)
			//IL_0020: Expected O, but got Unknown
			//IL_002e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0038: Expected O, but got Unknown
			//IL_0046: Unknown result type (might be due to invalid IL or missing references)
			//IL_0050: Expected O, but got Unknown
			//IL_006d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0077: Expected O, but got Unknown
			//IL_0085: Unknown result type (might be due to invalid IL or missing references)
			//IL_008f: Expected O, but got Unknown
			//IL_009d: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a7: Expected O, but got Unknown
			if (_TextBox1 != null)
			{
				((Control)_TextBox1).DragDrop -= new DragEventHandler(TextBox1_DragDrop);
				((Control)_TextBox1).DragEnter -= new DragEventHandler(TextBox1_DragEnter);
				((Control)_TextBox1).KeyPress -= new KeyPressEventHandler(TextBox_KeyPress);
			}
			_TextBox1 = value;
			if (_TextBox1 != null)
			{
				((Control)_TextBox1).DragDrop += new DragEventHandler(TextBox1_DragDrop);
				((Control)_TextBox1).DragEnter += new DragEventHandler(TextBox1_DragEnter);
				((Control)_TextBox1).KeyPress += new KeyPressEventHandler(TextBox_KeyPress);
			}
		}
	}

	internal virtual Label Label98
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label98;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label98 = value;
		}
	}

	internal virtual Label Label96
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label96;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label96 = value;
		}
	}

	internal virtual Label Label94
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label94;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label94 = value;
		}
	}

	internal virtual Label Label89
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label89;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label89 = value;
		}
	}

	internal virtual Label Label26
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label26;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label26 = value;
		}
	}

	internal virtual Label Label56
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label56;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label56 = value;
		}
	}

	internal virtual Label Label34
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label34;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label34 = value;
		}
	}

	internal virtual Label Label97
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label97;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label97 = value;
		}
	}

	internal virtual Label Label95
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label95;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label95 = value;
		}
	}

	internal virtual Label Label93
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label93;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label93 = value;
		}
	}

	internal virtual Label Label25
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label25;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label25 = value;
		}
	}

	internal virtual Label Label57
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label57;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label57 = value;
		}
	}

	internal virtual Label Label41
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label41;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label41 = value;
		}
	}

	internal virtual Label Label58
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label58;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label58 = value;
		}
	}

	internal virtual Label Label28
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label28;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label28 = value;
		}
	}

	internal virtual Label Label59
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label59;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label59 = value;
		}
	}

	internal virtual Label Label42
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label42;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label42 = value;
		}
	}

	internal virtual Label Label60
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label60;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label60 = value;
		}
	}

	internal virtual Label Label35
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label35;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label35 = value;
		}
	}

	internal virtual Label Label61
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label61;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label61 = value;
		}
	}

	internal virtual Label Label43
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label43;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label43 = value;
		}
	}

	internal virtual Label Label62
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label62;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label62 = value;
		}
	}

	internal virtual Label Label30
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label30;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label30 = value;
		}
	}

	internal virtual Label Label63
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label63;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label63 = value;
		}
	}

	internal virtual Label Label44
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label44;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label44 = value;
		}
	}

	internal virtual Label Label64
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label64;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label64 = value;
		}
	}

	internal virtual Label Label36
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label36;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label36 = value;
		}
	}

	internal virtual Label Label65
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label65;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label65 = value;
		}
	}

	internal virtual Label Label45
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label45;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label45 = value;
		}
	}

	internal virtual Label Label66
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label66;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label66 = value;
		}
	}

	internal virtual Label Label27
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label27;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label27 = value;
		}
	}

	internal virtual Label Label67
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label67;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label67 = value;
		}
	}

	internal virtual Label Label46
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label46;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label46 = value;
		}
	}

	internal virtual Label Label68
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label68;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label68 = value;
		}
	}

	internal virtual Label Label37
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label37;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label37 = value;
		}
	}

	internal virtual Label Label69
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label69;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label69 = value;
		}
	}

	internal virtual Label Label47
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label47;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label47 = value;
		}
	}

	internal virtual Label Label70
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label70;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label70 = value;
		}
	}

	internal virtual Label Label31
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label31;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label31 = value;
		}
	}

	internal virtual Label Label71
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label71;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label71 = value;
		}
	}

	internal virtual Label Label48
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label48;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label48 = value;
		}
	}

	internal virtual Label Label72
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label72;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label72 = value;
		}
	}

	internal virtual Label Label38
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label38;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label38 = value;
		}
	}

	internal virtual Label Label73
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label73;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label73 = value;
		}
	}

	internal virtual Label Label49
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label49;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label49 = value;
		}
	}

	internal virtual Label Label74
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label74;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label74 = value;
		}
	}

	internal virtual Label Label50
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label50;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label50 = value;
		}
	}

	internal virtual Label Label75
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label75;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label75 = value;
		}
	}

	internal virtual Label Label85
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label85;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label85 = value;
		}
	}

	internal virtual Label Label55
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label55;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label55 = value;
		}
	}

	internal virtual Label Label32
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label32;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label32 = value;
		}
	}

	internal virtual Label Label84
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label84;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label84 = value;
		}
	}

	internal virtual Label Label76
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label76;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label76 = value;
		}
	}

	internal virtual Label Label33
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label33;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label33 = value;
		}
	}

	internal virtual Label Label51
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label51;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label51 = value;
		}
	}

	internal virtual Label Label83
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label83;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label83 = value;
		}
	}

	internal virtual Label Label77
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label77;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label77 = value;
		}
	}

	internal virtual Label Label54
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label54;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label54 = value;
		}
	}

	internal virtual Label Label39
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label39;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label39 = value;
		}
	}

	internal virtual Label Label82
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label82;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label82 = value;
		}
	}

	internal virtual Label Label78
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label78;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label78 = value;
		}
	}

	internal virtual Label Label40
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label40;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label40 = value;
		}
	}

	internal virtual Label Label52
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label52;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label52 = value;
		}
	}

	internal virtual Label Label81
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label81;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label81 = value;
		}
	}

	internal virtual Label Label79
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label79;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label79 = value;
		}
	}

	internal virtual Label Label53
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label53;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label53 = value;
		}
	}

	internal virtual Label Label80
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label80;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label80 = value;
		}
	}

	internal virtual Label Label29
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label29;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label29 = value;
		}
	}

	internal virtual GroupBox GroupBox_現在曲順番
	{
		[DebuggerNonUserCode]
		get
		{
			return _GroupBox_現在曲順番;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_GroupBox_現在曲順番 = value;
		}
	}

	internal virtual ListView ListView_現在BGM
	{
		[DebuggerNonUserCode]
		get
		{
			return _ListView_現在BGM;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_ListView_現在BGM = value;
		}
	}

	internal virtual GroupBox GroupBox_HES読込
	{
		[DebuggerNonUserCode]
		get
		{
			return _GroupBox_HES読込;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_GroupBox_HES読込 = value;
		}
	}

	internal virtual Button Button1
	{
		[DebuggerNonUserCode]
		get
		{
			return _Button1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_Button1 != null)
			{
				((Control)_Button1).Click -= Button1_Click;
			}
			_Button1 = value;
			if (_Button1 != null)
			{
				((Control)_Button1).Click += Button1_Click;
			}
		}
	}

	internal virtual TextBox TextBox_BGM_ファイル名
	{
		[DebuggerNonUserCode]
		get
		{
			return _TextBox_BGM_ファイル名;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			//IL_0016: Unknown result type (might be due to invalid IL or missing references)
			//IL_0020: Expected O, but got Unknown
			//IL_002e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0038: Expected O, but got Unknown
			//IL_0055: Unknown result type (might be due to invalid IL or missing references)
			//IL_005f: Expected O, but got Unknown
			//IL_006d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0077: Expected O, but got Unknown
			if (_TextBox_BGM_ファイル名 != null)
			{
				((Control)_TextBox_BGM_ファイル名).DragEnter -= new DragEventHandler(TextBox_BGM_ファイル名_DragEnter);
				((Control)_TextBox_BGM_ファイル名).DragDrop -= new DragEventHandler(TextBox_BGM_ファイル名_DragDrop);
			}
			_TextBox_BGM_ファイル名 = value;
			if (_TextBox_BGM_ファイル名 != null)
			{
				((Control)_TextBox_BGM_ファイル名).DragEnter += new DragEventHandler(TextBox_BGM_ファイル名_DragEnter);
				((Control)_TextBox_BGM_ファイル名).DragDrop += new DragEventHandler(TextBox_BGM_ファイル名_DragDrop);
			}
		}
	}

	internal virtual Label Label86
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label86;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label86 = value;
		}
	}

	internal virtual SaveFileDialog SaveFileDialog1
	{
		[DebuggerNonUserCode]
		get
		{
			return _SaveFileDialog1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_SaveFileDialog1 = value;
		}
	}

	internal virtual Label Label11
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label11;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label11 = value;
		}
	}

	internal virtual TextBox TextBox_TMC
	{
		[DebuggerNonUserCode]
		get
		{
			return _TextBox_TMC;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TextBox_TMC = value;
		}
	}

	internal virtual Label Label8
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label8;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label8 = value;
		}
	}

	internal virtual TextBox TextBox_TMA
	{
		[DebuggerNonUserCode]
		get
		{
			return _TextBox_TMA;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TextBox_TMA = value;
		}
	}

	internal virtual GroupBox GroupBox1
	{
		[DebuggerNonUserCode]
		get
		{
			return _GroupBox1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_GroupBox1 = value;
		}
	}

	internal virtual Label Label14
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label14;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label14 = value;
		}
	}

	internal virtual Label Label13
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label13;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label13 = value;
		}
	}

	internal virtual Label Label12
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label12;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label12 = value;
		}
	}

	internal virtual TextBox TextBox_GBS_コピーライト
	{
		[DebuggerNonUserCode]
		get
		{
			return _TextBox_GBS_コピーライト;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_TextBox_GBS_コピーライト != null)
			{
				((Control)_TextBox_GBS_コピーライト).TextChanged -= TextBox_GBS_メーカー_TextChanged;
			}
			_TextBox_GBS_コピーライト = value;
			if (_TextBox_GBS_コピーライト != null)
			{
				((Control)_TextBox_GBS_コピーライト).TextChanged += TextBox_GBS_メーカー_TextChanged;
			}
		}
	}

	internal virtual TextBox TextBox_GBS_アーティスト
	{
		[DebuggerNonUserCode]
		get
		{
			return _TextBox_GBS_アーティスト;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_TextBox_GBS_アーティスト != null)
			{
				((Control)_TextBox_GBS_アーティスト).TextChanged -= TextBox_GBS_作曲者_TextChanged;
			}
			_TextBox_GBS_アーティスト = value;
			if (_TextBox_GBS_アーティスト != null)
			{
				((Control)_TextBox_GBS_アーティスト).TextChanged += TextBox_GBS_作曲者_TextChanged;
			}
		}
	}

	internal virtual TextBox TextBox_GBS_タイトル
	{
		[DebuggerNonUserCode]
		get
		{
			return _TextBox_GBS_タイトル;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_TextBox_GBS_タイトル != null)
			{
				((Control)_TextBox_GBS_タイトル).TextChanged -= TextBox_GBS_タイトル_TextChanged;
			}
			_TextBox_GBS_タイトル = value;
			if (_TextBox_GBS_タイトル != null)
			{
				((Control)_TextBox_GBS_タイトル).TextChanged += TextBox_GBS_タイトル_TextChanged;
			}
		}
	}

	internal virtual TextBox TextBox_曲数
	{
		[DebuggerNonUserCode]
		get
		{
			return _TextBox_曲数;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TextBox_曲数 = value;
		}
	}

	internal virtual Label Label15
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label15;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label15 = value;
		}
	}

	internal virtual Label 曲名文字数
	{
		[DebuggerNonUserCode]
		get
		{
			return _曲名文字数;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_曲名文字数 = value;
		}
	}

	internal virtual Label コピーライト文字数
	{
		[DebuggerNonUserCode]
		get
		{
			return _コピーライト文字数;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_コピーライト文字数 = value;
		}
	}

	internal virtual Label アーティスト文字数
	{
		[DebuggerNonUserCode]
		get
		{
			return _アーティスト文字数;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_アーティスト文字数 = value;
		}
	}

	internal virtual GroupBox GroupBox_効果音設定
	{
		[DebuggerNonUserCode]
		get
		{
			return _GroupBox_効果音設定;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_GroupBox_効果音設定 = value;
		}
	}

	internal virtual RadioButton RB_効果音削除しない
	{
		[DebuggerNonUserCode]
		get
		{
			return _RB_効果音削除しない;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_RB_効果音削除しない = value;
		}
	}

	internal virtual RadioButton RB_効果音削除する
	{
		[DebuggerNonUserCode]
		get
		{
			return _RB_効果音削除する;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_RB_効果音削除する = value;
		}
	}

	public Form1()
	{
		((Form)this).Load += Form1_Load;
		CRC32Table = new int[256];
		InitializeComponent();
	}

	[DebuggerNonUserCode]
	protected override void Dispose(bool disposing)
	{
		if (disposing && components != null)
		{
			components.Dispose();
		}
		((Form)this).Dispose(disposing);
	}

	[DebuggerStepThrough]
	private void InitializeComponent()
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Expected O, but got Unknown
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Expected O, but got Unknown
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Expected O, but got Unknown
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Expected O, but got Unknown
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Expected O, but got Unknown
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Expected O, but got Unknown
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Expected O, but got Unknown
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Expected O, but got Unknown
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Expected O, but got Unknown
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Expected O, but got Unknown
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0089: Expected O, but got Unknown
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0094: Expected O, but got Unknown
		//IL_0095: Unknown result type (might be due to invalid IL or missing references)
		//IL_009f: Expected O, but got Unknown
		//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00aa: Expected O, but got Unknown
		//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b5: Expected O, but got Unknown
		//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c0: Expected O, but got Unknown
		//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cb: Expected O, but got Unknown
		//IL_00cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d6: Expected O, but got Unknown
		//IL_00d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e1: Expected O, but got Unknown
		//IL_00e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ec: Expected O, but got Unknown
		//IL_00ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f7: Expected O, but got Unknown
		//IL_00f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0102: Expected O, but got Unknown
		//IL_0103: Unknown result type (might be due to invalid IL or missing references)
		//IL_010d: Expected O, but got Unknown
		//IL_010e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0118: Expected O, but got Unknown
		//IL_0119: Unknown result type (might be due to invalid IL or missing references)
		//IL_0123: Expected O, but got Unknown
		//IL_0124: Unknown result type (might be due to invalid IL or missing references)
		//IL_012e: Expected O, but got Unknown
		//IL_012f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0139: Expected O, but got Unknown
		//IL_013a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0144: Expected O, but got Unknown
		//IL_0145: Unknown result type (might be due to invalid IL or missing references)
		//IL_014f: Expected O, but got Unknown
		//IL_0150: Unknown result type (might be due to invalid IL or missing references)
		//IL_015a: Expected O, but got Unknown
		//IL_015b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0165: Expected O, but got Unknown
		//IL_0166: Unknown result type (might be due to invalid IL or missing references)
		//IL_0170: Expected O, but got Unknown
		//IL_0171: Unknown result type (might be due to invalid IL or missing references)
		//IL_017b: Expected O, but got Unknown
		//IL_017c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0186: Expected O, but got Unknown
		//IL_0187: Unknown result type (might be due to invalid IL or missing references)
		//IL_0191: Expected O, but got Unknown
		//IL_0192: Unknown result type (might be due to invalid IL or missing references)
		//IL_019c: Expected O, but got Unknown
		//IL_019d: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a7: Expected O, but got Unknown
		//IL_01a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b2: Expected O, but got Unknown
		//IL_01b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01bd: Expected O, but got Unknown
		//IL_01be: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c8: Expected O, but got Unknown
		//IL_01c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d3: Expected O, but got Unknown
		//IL_01d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01de: Expected O, but got Unknown
		//IL_01df: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e9: Expected O, but got Unknown
		//IL_01ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f4: Expected O, but got Unknown
		//IL_01f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ff: Expected O, but got Unknown
		//IL_0200: Unknown result type (might be due to invalid IL or missing references)
		//IL_020a: Expected O, but got Unknown
		//IL_020b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0215: Expected O, but got Unknown
		//IL_0216: Unknown result type (might be due to invalid IL or missing references)
		//IL_0220: Expected O, but got Unknown
		//IL_0221: Unknown result type (might be due to invalid IL or missing references)
		//IL_022b: Expected O, but got Unknown
		//IL_022c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0236: Expected O, but got Unknown
		//IL_0237: Unknown result type (might be due to invalid IL or missing references)
		//IL_0241: Expected O, but got Unknown
		//IL_0242: Unknown result type (might be due to invalid IL or missing references)
		//IL_024c: Expected O, but got Unknown
		//IL_024d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0257: Expected O, but got Unknown
		//IL_0258: Unknown result type (might be due to invalid IL or missing references)
		//IL_0262: Expected O, but got Unknown
		//IL_0263: Unknown result type (might be due to invalid IL or missing references)
		//IL_026d: Expected O, but got Unknown
		//IL_026e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0278: Expected O, but got Unknown
		//IL_0279: Unknown result type (might be due to invalid IL or missing references)
		//IL_0283: Expected O, but got Unknown
		//IL_0284: Unknown result type (might be due to invalid IL or missing references)
		//IL_028e: Expected O, but got Unknown
		//IL_028f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0299: Expected O, but got Unknown
		//IL_029a: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a4: Expected O, but got Unknown
		//IL_02a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_02af: Expected O, but got Unknown
		//IL_02b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ba: Expected O, but got Unknown
		//IL_02bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c5: Expected O, but got Unknown
		//IL_02c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d0: Expected O, but got Unknown
		//IL_02d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_02db: Expected O, but got Unknown
		//IL_02dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e6: Expected O, but got Unknown
		//IL_02e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f1: Expected O, but got Unknown
		//IL_02f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_02fc: Expected O, but got Unknown
		//IL_02fd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0307: Expected O, but got Unknown
		//IL_0308: Unknown result type (might be due to invalid IL or missing references)
		//IL_0312: Expected O, but got Unknown
		//IL_0313: Unknown result type (might be due to invalid IL or missing references)
		//IL_031d: Expected O, but got Unknown
		//IL_031e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0328: Expected O, but got Unknown
		//IL_0329: Unknown result type (might be due to invalid IL or missing references)
		//IL_0333: Expected O, but got Unknown
		//IL_0334: Unknown result type (might be due to invalid IL or missing references)
		//IL_033e: Expected O, but got Unknown
		//IL_033f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0349: Expected O, but got Unknown
		//IL_034a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0354: Expected O, but got Unknown
		//IL_0355: Unknown result type (might be due to invalid IL or missing references)
		//IL_035f: Expected O, but got Unknown
		//IL_0360: Unknown result type (might be due to invalid IL or missing references)
		//IL_036a: Expected O, but got Unknown
		//IL_036b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0375: Expected O, but got Unknown
		//IL_0376: Unknown result type (might be due to invalid IL or missing references)
		//IL_0380: Expected O, but got Unknown
		//IL_0381: Unknown result type (might be due to invalid IL or missing references)
		//IL_038b: Expected O, but got Unknown
		//IL_038c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0396: Expected O, but got Unknown
		//IL_0397: Unknown result type (might be due to invalid IL or missing references)
		//IL_03a1: Expected O, but got Unknown
		//IL_03a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_03ac: Expected O, but got Unknown
		//IL_03ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_03b7: Expected O, but got Unknown
		//IL_03b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_03c2: Expected O, but got Unknown
		//IL_03c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_03cd: Expected O, but got Unknown
		//IL_03ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_03d8: Expected O, but got Unknown
		//IL_03d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_03e3: Expected O, but got Unknown
		//IL_03e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_03ee: Expected O, but got Unknown
		//IL_03ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_03f9: Expected O, but got Unknown
		//IL_03fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_0404: Expected O, but got Unknown
		//IL_0405: Unknown result type (might be due to invalid IL or missing references)
		//IL_040f: Expected O, but got Unknown
		//IL_0410: Unknown result type (might be due to invalid IL or missing references)
		//IL_041a: Expected O, but got Unknown
		//IL_041b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0425: Expected O, but got Unknown
		//IL_0426: Unknown result type (might be due to invalid IL or missing references)
		//IL_0430: Expected O, but got Unknown
		//IL_0431: Unknown result type (might be due to invalid IL or missing references)
		//IL_043b: Expected O, but got Unknown
		//IL_043c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0446: Expected O, but got Unknown
		//IL_0447: Unknown result type (might be due to invalid IL or missing references)
		//IL_0451: Expected O, but got Unknown
		//IL_0452: Unknown result type (might be due to invalid IL or missing references)
		//IL_045c: Expected O, but got Unknown
		//IL_045d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0467: Expected O, but got Unknown
		//IL_0468: Unknown result type (might be due to invalid IL or missing references)
		//IL_0472: Expected O, but got Unknown
		//IL_0473: Unknown result type (might be due to invalid IL or missing references)
		//IL_047d: Expected O, but got Unknown
		//IL_047e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0488: Expected O, but got Unknown
		//IL_0489: Unknown result type (might be due to invalid IL or missing references)
		//IL_0493: Expected O, but got Unknown
		//IL_0494: Unknown result type (might be due to invalid IL or missing references)
		//IL_049e: Expected O, but got Unknown
		//IL_049f: Unknown result type (might be due to invalid IL or missing references)
		//IL_04a9: Expected O, but got Unknown
		//IL_04aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_04b4: Expected O, but got Unknown
		//IL_04b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_04bf: Expected O, but got Unknown
		//IL_04c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_04ca: Expected O, but got Unknown
		//IL_04cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_04d5: Expected O, but got Unknown
		//IL_04d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_04e0: Expected O, but got Unknown
		//IL_04e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_04eb: Expected O, but got Unknown
		//IL_04ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_04f6: Expected O, but got Unknown
		//IL_04f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0501: Expected O, but got Unknown
		//IL_0502: Unknown result type (might be due to invalid IL or missing references)
		//IL_050c: Expected O, but got Unknown
		//IL_050d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0517: Expected O, but got Unknown
		//IL_0518: Unknown result type (might be due to invalid IL or missing references)
		//IL_0522: Expected O, but got Unknown
		//IL_0523: Unknown result type (might be due to invalid IL or missing references)
		//IL_052d: Expected O, but got Unknown
		//IL_052e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0538: Expected O, but got Unknown
		//IL_0539: Unknown result type (might be due to invalid IL or missing references)
		//IL_0543: Expected O, but got Unknown
		//IL_0544: Unknown result type (might be due to invalid IL or missing references)
		//IL_054e: Expected O, but got Unknown
		//IL_054f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0559: Expected O, but got Unknown
		//IL_055a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0564: Expected O, but got Unknown
		//IL_0565: Unknown result type (might be due to invalid IL or missing references)
		//IL_056f: Expected O, but got Unknown
		//IL_0570: Unknown result type (might be due to invalid IL or missing references)
		//IL_057a: Expected O, but got Unknown
		//IL_057b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0585: Expected O, but got Unknown
		//IL_0586: Unknown result type (might be due to invalid IL or missing references)
		//IL_0590: Expected O, but got Unknown
		//IL_0591: Unknown result type (might be due to invalid IL or missing references)
		//IL_059b: Expected O, but got Unknown
		//IL_059c: Unknown result type (might be due to invalid IL or missing references)
		//IL_05a6: Expected O, but got Unknown
		//IL_05a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_05b1: Expected O, but got Unknown
		//IL_05b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_05bc: Expected O, but got Unknown
		//IL_05bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_05c7: Expected O, but got Unknown
		//IL_05c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_05d2: Expected O, but got Unknown
		//IL_05d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_05dd: Expected O, but got Unknown
		//IL_05de: Unknown result type (might be due to invalid IL or missing references)
		//IL_05e8: Expected O, but got Unknown
		//IL_05e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_05f3: Expected O, but got Unknown
		//IL_05f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_05fe: Expected O, but got Unknown
		//IL_05ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_0609: Expected O, but got Unknown
		//IL_060a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0614: Expected O, but got Unknown
		//IL_0615: Unknown result type (might be due to invalid IL or missing references)
		//IL_061f: Expected O, but got Unknown
		//IL_0620: Unknown result type (might be due to invalid IL or missing references)
		//IL_062a: Expected O, but got Unknown
		//IL_062b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0635: Expected O, but got Unknown
		//IL_0636: Unknown result type (might be due to invalid IL or missing references)
		//IL_0640: Expected O, but got Unknown
		//IL_0641: Unknown result type (might be due to invalid IL or missing references)
		//IL_064b: Expected O, but got Unknown
		//IL_064c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0656: Expected O, but got Unknown
		//IL_0657: Unknown result type (might be due to invalid IL or missing references)
		//IL_0661: Expected O, but got Unknown
		//IL_0662: Unknown result type (might be due to invalid IL or missing references)
		//IL_066c: Expected O, but got Unknown
		//IL_066d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0677: Expected O, but got Unknown
		//IL_0678: Unknown result type (might be due to invalid IL or missing references)
		//IL_0682: Expected O, but got Unknown
		//IL_0683: Unknown result type (might be due to invalid IL or missing references)
		//IL_068d: Expected O, but got Unknown
		//IL_068e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0698: Expected O, but got Unknown
		//IL_0699: Unknown result type (might be due to invalid IL or missing references)
		//IL_06a3: Expected O, but got Unknown
		//IL_06a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_06ae: Expected O, but got Unknown
		//IL_06af: Unknown result type (might be due to invalid IL or missing references)
		//IL_06b9: Expected O, but got Unknown
		//IL_06ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_06c4: Expected O, but got Unknown
		//IL_06c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_06cf: Expected O, but got Unknown
		//IL_06d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_06da: Expected O, but got Unknown
		//IL_06db: Unknown result type (might be due to invalid IL or missing references)
		//IL_06e5: Expected O, but got Unknown
		//IL_06e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_06f0: Expected O, but got Unknown
		//IL_06f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_06fb: Expected O, but got Unknown
		//IL_06fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0706: Expected O, but got Unknown
		//IL_0707: Unknown result type (might be due to invalid IL or missing references)
		//IL_0711: Expected O, but got Unknown
		//IL_0712: Unknown result type (might be due to invalid IL or missing references)
		//IL_071c: Expected O, but got Unknown
		//IL_071d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0727: Expected O, but got Unknown
		//IL_0728: Unknown result type (might be due to invalid IL or missing references)
		//IL_0732: Expected O, but got Unknown
		//IL_0733: Unknown result type (might be due to invalid IL or missing references)
		//IL_073d: Expected O, but got Unknown
		//IL_073e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0748: Expected O, but got Unknown
		//IL_0749: Unknown result type (might be due to invalid IL or missing references)
		//IL_0753: Expected O, but got Unknown
		//IL_0754: Unknown result type (might be due to invalid IL or missing references)
		//IL_075e: Expected O, but got Unknown
		//IL_075f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0769: Expected O, but got Unknown
		//IL_076a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0774: Expected O, but got Unknown
		//IL_0775: Unknown result type (might be due to invalid IL or missing references)
		//IL_077f: Expected O, but got Unknown
		//IL_0780: Unknown result type (might be due to invalid IL or missing references)
		//IL_078a: Expected O, but got Unknown
		//IL_078b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0795: Expected O, but got Unknown
		//IL_0796: Unknown result type (might be due to invalid IL or missing references)
		//IL_07a0: Expected O, but got Unknown
		//IL_07a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_07ab: Expected O, but got Unknown
		//IL_07ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_07b6: Expected O, but got Unknown
		//IL_07b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_07c1: Expected O, but got Unknown
		//IL_07c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_07cc: Expected O, but got Unknown
		//IL_07cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_07d7: Expected O, but got Unknown
		//IL_07d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_07e2: Expected O, but got Unknown
		//IL_07e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_07ed: Expected O, but got Unknown
		//IL_07ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_07f8: Expected O, but got Unknown
		//IL_07f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0803: Expected O, but got Unknown
		//IL_0804: Unknown result type (might be due to invalid IL or missing references)
		//IL_080e: Expected O, but got Unknown
		//IL_080f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0819: Expected O, but got Unknown
		//IL_081a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0824: Expected O, but got Unknown
		//IL_0825: Unknown result type (might be due to invalid IL or missing references)
		//IL_082f: Expected O, but got Unknown
		//IL_0830: Unknown result type (might be due to invalid IL or missing references)
		//IL_083a: Expected O, but got Unknown
		//IL_083b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0845: Expected O, but got Unknown
		//IL_0846: Unknown result type (might be due to invalid IL or missing references)
		//IL_0850: Expected O, but got Unknown
		//IL_0851: Unknown result type (might be due to invalid IL or missing references)
		//IL_085b: Expected O, but got Unknown
		//IL_085c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0866: Expected O, but got Unknown
		//IL_0867: Unknown result type (might be due to invalid IL or missing references)
		//IL_0871: Expected O, but got Unknown
		//IL_0872: Unknown result type (might be due to invalid IL or missing references)
		//IL_087c: Expected O, but got Unknown
		//IL_087d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0887: Expected O, but got Unknown
		//IL_0888: Unknown result type (might be due to invalid IL or missing references)
		//IL_0892: Expected O, but got Unknown
		//IL_0893: Unknown result type (might be due to invalid IL or missing references)
		//IL_089d: Expected O, but got Unknown
		//IL_089e: Unknown result type (might be due to invalid IL or missing references)
		//IL_08a8: Expected O, but got Unknown
		//IL_08a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_08b3: Expected O, but got Unknown
		//IL_08b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_08be: Expected O, but got Unknown
		//IL_08bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_08c9: Expected O, but got Unknown
		//IL_08ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_08d4: Expected O, but got Unknown
		//IL_08d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_08df: Expected O, but got Unknown
		//IL_0acb: Unknown result type (might be due to invalid IL or missing references)
		//IL_184e: Unknown result type (might be due to invalid IL or missing references)
		//IL_1858: Expected O, but got Unknown
		//IL_18d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_18e3: Expected O, but got Unknown
		//IL_256d: Unknown result type (might be due to invalid IL or missing references)
		//IL_2577: Expected O, but got Unknown
		//IL_277c: Unknown result type (might be due to invalid IL or missing references)
		//IL_3872: Unknown result type (might be due to invalid IL or missing references)
		//IL_387c: Expected O, but got Unknown
		//IL_4f01: Unknown result type (might be due to invalid IL or missing references)
		//IL_4f0b: Expected O, but got Unknown
		//IL_4f8b: Unknown result type (might be due to invalid IL or missing references)
		//IL_4f95: Expected O, but got Unknown
		//IL_5015: Unknown result type (might be due to invalid IL or missing references)
		//IL_501f: Expected O, but got Unknown
		//IL_509f: Unknown result type (might be due to invalid IL or missing references)
		//IL_50a9: Expected O, but got Unknown
		//IL_525e: Unknown result type (might be due to invalid IL or missing references)
		//IL_5268: Expected O, but got Unknown
		//IL_52e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_52f2: Expected O, but got Unknown
		//IL_5372: Unknown result type (might be due to invalid IL or missing references)
		//IL_537c: Expected O, but got Unknown
		//IL_53fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_5406: Expected O, but got Unknown
		//IL_6f4a: Unknown result type (might be due to invalid IL or missing references)
		//IL_6f54: Expected O, but got Unknown
		ComponentResourceManager componentResourceManager = new ComponentResourceManager(typeof(Form1));
		TabControl1 = new TabControl();
		TabPage1 = new TabPage();
		GroupBox_保存名設定 = new GroupBox();
		RadioButton_タイトル同 = new RadioButton();
		RadioButton_ファイル名同 = new RadioButton();
		GroupBox_タイトル選択 = new GroupBox();
		ComboBox_タイトル選択 = new ComboBox();
		GroupBox_GB読込 = new GroupBox();
		TextBox_ファイル名 = new TextBox();
		Button_参照 = new Button();
		Label3 = new Label();
		GroupBox_GBS作成情報 = new GroupBox();
		GroupBox_効果音設定 = new GroupBox();
		RB_効果音削除しない = new RadioButton();
		RB_効果音削除する = new RadioButton();
		GroupBox1 = new GroupBox();
		コピーライト文字数 = new Label();
		アーティスト文字数 = new Label();
		曲名文字数 = new Label();
		Label14 = new Label();
		Label13 = new Label();
		Label12 = new Label();
		TextBox_GBS_コピーライト = new TextBox();
		TextBox_GBS_アーティスト = new TextBox();
		TextBox_GBS_タイトル = new TextBox();
		TextBox_効果音数 = new TextBox();
		TextBox_BGM数 = new TextBox();
		Label23 = new Label();
		Label22 = new Label();
		TextBox_ROM情報_タイトル = new TextBox();
		Label1 = new Label();
		GroupBox3 = new GroupBox();
		TextBox_曲数 = new TextBox();
		Label15 = new Label();
		Label11 = new Label();
		TextBox_TMC = new TextBox();
		Label8 = new Label();
		TextBox_TMA = new TextBox();
		TextBox_GBSサイズ = new TextBox();
		Label4 = new Label();
		Label2 = new Label();
		TextBox_開始曲 = new TextBox();
		Label10 = new Label();
		TextBox_VER = new TextBox();
		Label9 = new Label();
		TextBox_stak = new TextBox();
		スタック = new Label();
		TextBox_load = new TextBox();
		TextBox_init = new TextBox();
		Label7 = new Label();
		TextBox_play = new TextBox();
		Label6 = new Label();
		Label5 = new Label();
		Button_GBS保存 = new Button();
		TextBox_コメント = new TextBox();
		TabPage2 = new TabPage();
		GroupBox7 = new GroupBox();
		Label90 = new Label();
		GroupBox_hes情報 = new GroupBox();
		TextBox_BGM_効果音数 = new TextBox();
		Label88 = new Label();
		TextBox_BGM_BGM数 = new TextBox();
		Label87 = new Label();
		TextBox_BGM_タイトル = new TextBox();
		Label24 = new Label();
		GroupBox_曲順編集 = new GroupBox();
		Button_クリア = new Button();
		Label92 = new Label();
		Button_保存 = new Button();
		ListView_可能BGM = new ListView();
		TextBox60 = new TextBox();
		TextBox45 = new TextBox();
		TextBox30 = new TextBox();
		TextBox15 = new TextBox();
		TextBox59 = new TextBox();
		TextBox44 = new TextBox();
		TextBox29 = new TextBox();
		TextBox14 = new TextBox();
		TextBox58 = new TextBox();
		TextBox43 = new TextBox();
		TextBox28 = new TextBox();
		TextBox13 = new TextBox();
		TextBox57 = new TextBox();
		TextBox42 = new TextBox();
		TextBox27 = new TextBox();
		TextBox12 = new TextBox();
		TextBox56 = new TextBox();
		TextBox41 = new TextBox();
		TextBox26 = new TextBox();
		TextBox11 = new TextBox();
		TextBox55 = new TextBox();
		TextBox40 = new TextBox();
		TextBox25 = new TextBox();
		TextBox10 = new TextBox();
		TextBox54 = new TextBox();
		TextBox39 = new TextBox();
		TextBox24 = new TextBox();
		TextBox9 = new TextBox();
		TextBox53 = new TextBox();
		TextBox38 = new TextBox();
		TextBox23 = new TextBox();
		TextBox8 = new TextBox();
		TextBox52 = new TextBox();
		TextBox37 = new TextBox();
		TextBox22 = new TextBox();
		TextBox7 = new TextBox();
		TextBox51 = new TextBox();
		TextBox36 = new TextBox();
		TextBox21 = new TextBox();
		TextBox6 = new TextBox();
		TextBox50 = new TextBox();
		TextBox35 = new TextBox();
		TextBox20 = new TextBox();
		TextBox5 = new TextBox();
		TextBox49 = new TextBox();
		TextBox34 = new TextBox();
		TextBox19 = new TextBox();
		TextBox4 = new TextBox();
		TextBox48 = new TextBox();
		TextBox33 = new TextBox();
		TextBox18 = new TextBox();
		TextBox3 = new TextBox();
		TextBox47 = new TextBox();
		TextBox32 = new TextBox();
		TextBox17 = new TextBox();
		TextBox2 = new TextBox();
		TextBox46 = new TextBox();
		TextBox31 = new TextBox();
		TextBox16 = new TextBox();
		TextBox1 = new TextBox();
		Label98 = new Label();
		Label96 = new Label();
		Label94 = new Label();
		Label89 = new Label();
		Label26 = new Label();
		Label56 = new Label();
		Label34 = new Label();
		Label97 = new Label();
		Label95 = new Label();
		Label93 = new Label();
		Label25 = new Label();
		Label57 = new Label();
		Label41 = new Label();
		Label58 = new Label();
		Label28 = new Label();
		Label59 = new Label();
		Label42 = new Label();
		Label60 = new Label();
		Label35 = new Label();
		Label61 = new Label();
		Label43 = new Label();
		Label62 = new Label();
		Label30 = new Label();
		Label63 = new Label();
		Label44 = new Label();
		Label64 = new Label();
		Label36 = new Label();
		Label65 = new Label();
		Label45 = new Label();
		Label66 = new Label();
		Label27 = new Label();
		Label67 = new Label();
		Label46 = new Label();
		Label68 = new Label();
		Label37 = new Label();
		Label69 = new Label();
		Label47 = new Label();
		Label70 = new Label();
		Label31 = new Label();
		Label71 = new Label();
		Label48 = new Label();
		Label72 = new Label();
		Label38 = new Label();
		Label73 = new Label();
		Label49 = new Label();
		Label74 = new Label();
		Label50 = new Label();
		Label75 = new Label();
		Label85 = new Label();
		Label55 = new Label();
		Label32 = new Label();
		Label84 = new Label();
		Label76 = new Label();
		Label33 = new Label();
		Label51 = new Label();
		Label83 = new Label();
		Label77 = new Label();
		Label54 = new Label();
		Label39 = new Label();
		Label82 = new Label();
		Label78 = new Label();
		Label40 = new Label();
		Label52 = new Label();
		Label81 = new Label();
		Label79 = new Label();
		Label53 = new Label();
		Label80 = new Label();
		Label29 = new Label();
		GroupBox_現在曲順番 = new GroupBox();
		ListView_現在BGM = new ListView();
		GroupBox_HES読込 = new GroupBox();
		Button1 = new Button();
		TextBox_BGM_ファイル名 = new TextBox();
		Label86 = new Label();
		SaveFileDialog1 = new SaveFileDialog();
		((Control)TabControl1).SuspendLayout();
		((Control)TabPage1).SuspendLayout();
		((Control)GroupBox_保存名設定).SuspendLayout();
		((Control)GroupBox_タイトル選択).SuspendLayout();
		((Control)GroupBox_GB読込).SuspendLayout();
		((Control)GroupBox_GBS作成情報).SuspendLayout();
		((Control)GroupBox_効果音設定).SuspendLayout();
		((Control)GroupBox1).SuspendLayout();
		((Control)GroupBox3).SuspendLayout();
		((Control)TabPage2).SuspendLayout();
		((Control)GroupBox7).SuspendLayout();
		((Control)GroupBox_hes情報).SuspendLayout();
		((Control)GroupBox_曲順編集).SuspendLayout();
		((Control)GroupBox_現在曲順番).SuspendLayout();
		((Control)GroupBox_HES読込).SuspendLayout();
		((Control)this).SuspendLayout();
		((Control)TabControl1).Controls.Add((Control)(object)TabPage1);
		((Control)TabControl1).Controls.Add((Control)(object)TabPage2);
		TabControl tabControl = TabControl1;
		Point location = new Point(12, 12);
		((Control)tabControl).Location = location;
		((Control)TabControl1).Name = "TabControl1";
		TabControl1.SelectedIndex = 0;
		TabControl tabControl2 = TabControl1;
		Size size = new Size(453, 479);
		((Control)tabControl2).Size = size;
		((Control)TabControl1).TabIndex = 34;
		((Control)TabPage1).Controls.Add((Control)(object)GroupBox_保存名設定);
		((Control)TabPage1).Controls.Add((Control)(object)GroupBox_タイトル選択);
		((Control)TabPage1).Controls.Add((Control)(object)GroupBox_GB読込);
		((Control)TabPage1).Controls.Add((Control)(object)GroupBox_GBS作成情報);
		((Control)TabPage1).Controls.Add((Control)(object)Button_GBS保存);
		((Control)TabPage1).Controls.Add((Control)(object)TextBox_コメント);
		TabPage tabPage = TabPage1;
		location = new Point(4, 21);
		tabPage.Location = location;
		((Control)TabPage1).Name = "TabPage1";
		TabPage tabPage2 = TabPage1;
		Padding padding = default(Padding);
		((Padding)(ref padding))._002Ector(3);
		((Control)tabPage2).Padding = padding;
		TabPage tabPage3 = TabPage1;
		size = new Size(445, 454);
		((Control)tabPage3).Size = size;
		TabPage1.TabIndex = 0;
		TabPage1.Text = "GBS 自動作成";
		TabPage1.UseVisualStyleBackColor = true;
		((Control)GroupBox_保存名設定).Controls.Add((Control)(object)RadioButton_タイトル同);
		((Control)GroupBox_保存名設定).Controls.Add((Control)(object)RadioButton_ファイル名同);
		((Control)GroupBox_保存名設定).Enabled = false;
		GroupBox groupBox_保存名設定 = GroupBox_保存名設定;
		location = new Point(6, 377);
		((Control)groupBox_保存名設定).Location = location;
		((Control)GroupBox_保存名設定).Name = "GroupBox_保存名設定";
		GroupBox groupBox_保存名設定2 = GroupBox_保存名設定;
		size = new Size(288, 46);
		((Control)groupBox_保存名設定2).Size = size;
		((Control)GroupBox_保存名設定).TabIndex = 34;
		GroupBox_保存名設定.TabStop = false;
		GroupBox_保存名設定.Text = "保存ファイル名\u3000設定";
		((ButtonBase)RadioButton_タイトル同).AutoSize = true;
		RadioButton radioButton_タイトル同 = RadioButton_タイトル同;
		location = new Point(160, 18);
		((Control)radioButton_タイトル同).Location = location;
		((Control)RadioButton_タイトル同).Name = "RadioButton_タイトル同";
		RadioButton radioButton_タイトル同2 = RadioButton_タイトル同;
		size = new Size(87, 16);
		((Control)radioButton_タイトル同2).Size = size;
		((Control)RadioButton_タイトル同).TabIndex = 1;
		((ButtonBase)RadioButton_タイトル同).Text = "タイトルと同じ";
		((ButtonBase)RadioButton_タイトル同).UseVisualStyleBackColor = true;
		((ButtonBase)RadioButton_ファイル名同).AutoSize = true;
		RadioButton_ファイル名同.Checked = true;
		RadioButton radioButton_ファイル名同 = RadioButton_ファイル名同;
		location = new Point(26, 18);
		((Control)radioButton_ファイル名同).Location = location;
		((Control)RadioButton_ファイル名同).Name = "RadioButton_ファイル名同";
		RadioButton radioButton_ファイル名同2 = RadioButton_ファイル名同;
		size = new Size(98, 16);
		((Control)radioButton_ファイル名同2).Size = size;
		((Control)RadioButton_ファイル名同).TabIndex = 0;
		RadioButton_ファイル名同.TabStop = true;
		((ButtonBase)RadioButton_ファイル名同).Text = "ファイル名と同じ";
		((ButtonBase)RadioButton_ファイル名同).UseVisualStyleBackColor = true;
		((Control)GroupBox_タイトル選択).Controls.Add((Control)(object)ComboBox_タイトル選択);
		((Control)GroupBox_タイトル選択).Enabled = false;
		GroupBox groupBox_タイトル選択 = GroupBox_タイトル選択;
		location = new Point(6, 57);
		((Control)groupBox_タイトル選択).Location = location;
		((Control)GroupBox_タイトル選択).Name = "GroupBox_タイトル選択";
		GroupBox groupBox_タイトル選択2 = GroupBox_タイトル選択;
		size = new Size(433, 50);
		((Control)groupBox_タイトル選択2).Size = size;
		((Control)GroupBox_タイトル選択).TabIndex = 33;
		GroupBox_タイトル選択.TabStop = false;
		GroupBox_タイトル選択.Text = "タイトル選択";
		((ListControl)ComboBox_タイトル選択).FormattingEnabled = true;
		ComboBox comboBox_タイトル選択 = ComboBox_タイトル選択;
		location = new Point(6, 18);
		((Control)comboBox_タイトル選択).Location = location;
		ComboBox_タイトル選択.MaxDropDownItems = 30;
		((Control)ComboBox_タイトル選択).Name = "ComboBox_タイトル選択";
		ComboBox comboBox_タイトル選択2 = ComboBox_タイトル選択;
		size = new Size(421, 20);
		((Control)comboBox_タイトル選択2).Size = size;
		((Control)ComboBox_タイトル選択).TabIndex = 0;
		((Control)GroupBox_GB読込).Controls.Add((Control)(object)TextBox_ファイル名);
		((Control)GroupBox_GB読込).Controls.Add((Control)(object)Button_参照);
		((Control)GroupBox_GB読込).Controls.Add((Control)(object)Label3);
		GroupBox groupBox_GB読込 = GroupBox_GB読込;
		location = new Point(6, 6);
		((Control)groupBox_GB読込).Location = location;
		((Control)GroupBox_GB読込).Name = "GroupBox_GB読込";
		GroupBox groupBox_GB読込2 = GroupBox_GB読込;
		size = new Size(433, 45);
		((Control)groupBox_GB読込2).Size = size;
		((Control)GroupBox_GB読込).TabIndex = 29;
		GroupBox_GB読込.TabStop = false;
		GroupBox_GB読込.Text = "作成元GB/GBC-ROMイメージファイル読込";
		((Control)TextBox_ファイル名).AllowDrop = true;
		((TextBoxBase)TextBox_ファイル名).BackColor = SystemColors.Window;
		TextBox textBox_ファイル名 = TextBox_ファイル名;
		location = new Point(76, 18);
		((Control)textBox_ファイル名).Location = location;
		((Control)TextBox_ファイル名).Name = "TextBox_ファイル名";
		((TextBoxBase)TextBox_ファイル名).ReadOnly = true;
		TextBox textBox_ファイル名2 = TextBox_ファイル名;
		size = new Size(305, 19);
		((Control)textBox_ファイル名2).Size = size;
		((Control)TextBox_ファイル名).TabIndex = 3;
		((Control)TextBox_ファイル名).Tag = "";
		Button button_参照 = Button_参照;
		location = new Point(387, 16);
		((Control)button_参照).Location = location;
		((Control)Button_参照).Name = "Button_参照";
		Button button_参照2 = Button_参照;
		size = new Size(40, 23);
		((Control)button_参照2).Size = size;
		((Control)Button_参照).TabIndex = 2;
		((Control)Button_参照).Tag = "";
		((ButtonBase)Button_参照).Text = "参照";
		((ButtonBase)Button_参照).UseVisualStyleBackColor = true;
		Label3.AutoSize = true;
		Label label = Label3;
		location = new Point(19, 21);
		((Control)label).Location = location;
		((Control)Label3).Name = "Label3";
		Label label2 = Label3;
		size = new Size(51, 12);
		((Control)label2).Size = size;
		((Control)Label3).TabIndex = 20;
		Label3.Text = "ファイル名";
		((Control)GroupBox_GBS作成情報).Controls.Add((Control)(object)GroupBox_効果音設定);
		((Control)GroupBox_GBS作成情報).Controls.Add((Control)(object)GroupBox1);
		((Control)GroupBox_GBS作成情報).Controls.Add((Control)(object)TextBox_効果音数);
		((Control)GroupBox_GBS作成情報).Controls.Add((Control)(object)TextBox_BGM数);
		((Control)GroupBox_GBS作成情報).Controls.Add((Control)(object)Label23);
		((Control)GroupBox_GBS作成情報).Controls.Add((Control)(object)Label22);
		((Control)GroupBox_GBS作成情報).Controls.Add((Control)(object)TextBox_ROM情報_タイトル);
		((Control)GroupBox_GBS作成情報).Controls.Add((Control)(object)Label1);
		((Control)GroupBox_GBS作成情報).Controls.Add((Control)(object)GroupBox3);
		((Control)GroupBox_GBS作成情報).Enabled = false;
		GroupBox groupBox_GBS作成情報 = GroupBox_GBS作成情報;
		location = new Point(6, 113);
		((Control)groupBox_GBS作成情報).Location = location;
		((Control)GroupBox_GBS作成情報).Name = "GroupBox_GBS作成情報";
		GroupBox groupBox_GBS作成情報2 = GroupBox_GBS作成情報;
		size = new Size(433, 258);
		((Control)groupBox_GBS作成情報2).Size = size;
		((Control)GroupBox_GBS作成情報).TabIndex = 32;
		GroupBox_GBS作成情報.TabStop = false;
		GroupBox_GBS作成情報.Text = "GBS作成情報";
		((Control)GroupBox_効果音設定).Controls.Add((Control)(object)RB_効果音削除しない);
		((Control)GroupBox_効果音設定).Controls.Add((Control)(object)RB_効果音削除する);
		GroupBox groupBox_効果音設定 = GroupBox_効果音設定;
		location = new Point(337, 156);
		((Control)groupBox_効果音設定).Location = location;
		((Control)GroupBox_効果音設定).Name = "GroupBox_効果音設定";
		GroupBox groupBox_効果音設定2 = GroupBox_効果音設定;
		size = new Size(90, 96);
		((Control)groupBox_効果音設定2).Size = size;
		((Control)GroupBox_効果音設定).TabIndex = 37;
		GroupBox_効果音設定.TabStop = false;
		GroupBox_効果音設定.Text = "効果音設定";
		((ButtonBase)RB_効果音削除しない).AutoSize = true;
		RadioButton rB_効果音削除しない = RB_効果音削除しない;
		location = new Point(6, 18);
		((Control)rB_効果音削除しない).Location = location;
		((Control)RB_効果音削除しない).Name = "RB_効果音削除しない";
		RadioButton rB_効果音削除しない2 = RB_効果音削除しない;
		size = new Size(76, 16);
		((Control)rB_効果音削除しない2).Size = size;
		((Control)RB_効果音削除しない).TabIndex = 1;
		RB_効果音削除しない.TabStop = true;
		((ButtonBase)RB_効果音削除しない).Text = "削除しない";
		((ButtonBase)RB_効果音削除しない).UseVisualStyleBackColor = true;
		((ButtonBase)RB_効果音削除する).AutoSize = true;
		RadioButton rB_効果音削除する = RB_効果音削除する;
		location = new Point(6, 40);
		((Control)rB_効果音削除する).Location = location;
		((Control)RB_効果音削除する).Name = "RB_効果音削除する";
		RadioButton rB_効果音削除する2 = RB_効果音削除する;
		size = new Size(66, 16);
		((Control)rB_効果音削除する2).Size = size;
		((Control)RB_効果音削除する).TabIndex = 0;
		RB_効果音削除する.TabStop = true;
		((ButtonBase)RB_効果音削除する).Text = "削除する";
		((ButtonBase)RB_効果音削除する).UseVisualStyleBackColor = true;
		((Control)GroupBox1).Controls.Add((Control)(object)コピーライト文字数);
		((Control)GroupBox1).Controls.Add((Control)(object)アーティスト文字数);
		((Control)GroupBox1).Controls.Add((Control)(object)曲名文字数);
		((Control)GroupBox1).Controls.Add((Control)(object)Label14);
		((Control)GroupBox1).Controls.Add((Control)(object)Label13);
		((Control)GroupBox1).Controls.Add((Control)(object)Label12);
		((Control)GroupBox1).Controls.Add((Control)(object)TextBox_GBS_コピーライト);
		((Control)GroupBox1).Controls.Add((Control)(object)TextBox_GBS_アーティスト);
		((Control)GroupBox1).Controls.Add((Control)(object)TextBox_GBS_タイトル);
		GroupBox groupBox = GroupBox1;
		location = new Point(6, 156);
		((Control)groupBox).Location = location;
		((Control)GroupBox1).Name = "GroupBox1";
		GroupBox groupBox2 = GroupBox1;
		size = new Size(325, 96);
		((Control)groupBox2).Size = size;
		((Control)GroupBox1).TabIndex = 36;
		GroupBox1.TabStop = false;
		GroupBox1.Text = "情報入力 [各項目 大文字16文字まで\u3000それ以降は削除] ";
		コピーライト文字数.AutoSize = true;
		Label obj = コピーライト文字数;
		location = new Point(273, 71);
		((Control)obj).Location = location;
		((Control)コピーライト文字数).Name = "コピーライト文字数";
		Label obj2 = コピーライト文字数;
		size = new Size(39, 12);
		((Control)obj2).Size = size;
		((Control)コピーライト文字数).TabIndex = 6;
		コピーライト文字数.Text = "(0.0字)";
		アーティスト文字数.AutoSize = true;
		Label obj3 = アーティスト文字数;
		location = new Point(273, 46);
		((Control)obj3).Location = location;
		((Control)アーティスト文字数).Name = "アーティスト文字数";
		Label obj4 = アーティスト文字数;
		size = new Size(39, 12);
		((Control)obj4).Size = size;
		((Control)アーティスト文字数).TabIndex = 6;
		アーティスト文字数.Text = "(0.0字)";
		曲名文字数.AutoSize = true;
		Label obj5 = 曲名文字数;
		location = new Point(273, 20);
		((Control)obj5).Location = location;
		((Control)曲名文字数).Name = "曲名文字数";
		Label obj6 = 曲名文字数;
		size = new Size(39, 12);
		((Control)obj6).Size = size;
		((Control)曲名文字数).TabIndex = 6;
		曲名文字数.Text = "(0.0字)";
		Label14.AutoSize = true;
		Label label3 = Label14;
		location = new Point(6, 71);
		((Control)label3).Location = location;
		((Control)Label14).Name = "Label14";
		Label label4 = Label14;
		size = new Size(57, 12);
		((Control)label4).Size = size;
		((Control)Label14).TabIndex = 5;
		Label14.Text = "コピーライト";
		Label13.AutoSize = true;
		Label label5 = Label13;
		location = new Point(6, 46);
		((Control)label5).Location = location;
		((Control)Label13).Name = "Label13";
		Label label6 = Label13;
		size = new Size(57, 12);
		((Control)label6).Size = size;
		((Control)Label13).TabIndex = 4;
		Label13.Text = "アーティスト";
		Label12.AutoSize = true;
		Label label7 = Label12;
		location = new Point(6, 21);
		((Control)label7).Location = location;
		((Control)Label12).Name = "Label12";
		Label label8 = Label12;
		size = new Size(40, 12);
		((Control)label8).Size = size;
		((Control)Label12).TabIndex = 3;
		Label12.Text = "タイトル";
		TextBox_GBS_コピーライト.AcceptsReturn = true;
		TextBox textBox_GBS_コピーライト = TextBox_GBS_コピーライト;
		location = new Point(69, 68);
		((Control)textBox_GBS_コピーライト).Location = location;
		((TextBoxBase)TextBox_GBS_コピーライト).MaxLength = 32;
		((Control)TextBox_GBS_コピーライト).Name = "TextBox_GBS_コピーライト";
		TextBox textBox_GBS_コピーライト2 = TextBox_GBS_コピーライト;
		size = new Size(198, 19);
		((Control)textBox_GBS_コピーライト2).Size = size;
		((Control)TextBox_GBS_コピーライト).TabIndex = 2;
		TextBox textBox_GBS_アーティスト = TextBox_GBS_アーティスト;
		location = new Point(69, 43);
		((Control)textBox_GBS_アーティスト).Location = location;
		((TextBoxBase)TextBox_GBS_アーティスト).MaxLength = 32;
		((Control)TextBox_GBS_アーティスト).Name = "TextBox_GBS_アーティスト";
		TextBox textBox_GBS_アーティスト2 = TextBox_GBS_アーティスト;
		size = new Size(198, 19);
		((Control)textBox_GBS_アーティスト2).Size = size;
		((Control)TextBox_GBS_アーティスト).TabIndex = 1;
		TextBox textBox_GBS_タイトル = TextBox_GBS_タイトル;
		location = new Point(69, 18);
		((Control)textBox_GBS_タイトル).Location = location;
		((TextBoxBase)TextBox_GBS_タイトル).MaxLength = 32;
		((Control)TextBox_GBS_タイトル).Name = "TextBox_GBS_タイトル";
		TextBox textBox_GBS_タイトル2 = TextBox_GBS_タイトル;
		size = new Size(198, 19);
		((Control)textBox_GBS_タイトル2).Size = size;
		((Control)TextBox_GBS_タイトル).TabIndex = 0;
		((TextBoxBase)TextBox_効果音数).BackColor = Color.WhiteSmoke;
		TextBox textBox_効果音数 = TextBox_効果音数;
		location = new Point(337, 30);
		((Control)textBox_効果音数).Location = location;
		((Control)TextBox_効果音数).Name = "TextBox_効果音数";
		((TextBoxBase)TextBox_効果音数).ReadOnly = true;
		TextBox textBox_効果音数2 = TextBox_効果音数;
		size = new Size(90, 19);
		((Control)textBox_効果音数2).Size = size;
		((Control)TextBox_効果音数).TabIndex = 35;
		TextBox_効果音数.TextAlign = (HorizontalAlignment)2;
		((TextBoxBase)TextBox_BGM数).BackColor = Color.WhiteSmoke;
		TextBox textBox_BGM数 = TextBox_BGM数;
		location = new Point(241, 30);
		((Control)textBox_BGM数).Location = location;
		((Control)TextBox_BGM数).Name = "TextBox_BGM数";
		((TextBoxBase)TextBox_BGM数).ReadOnly = true;
		TextBox textBox_BGM数2 = TextBox_BGM数;
		size = new Size(90, 19);
		((Control)textBox_BGM数2).Size = size;
		((Control)TextBox_BGM数).TabIndex = 34;
		TextBox_BGM数.TextAlign = (HorizontalAlignment)2;
		Label23.AutoSize = true;
		((Control)Label23).Font = new Font("MS UI Gothic", 9f, (FontStyle)0, (GraphicsUnit)3, (byte)128);
		Label label9 = Label23;
		location = new Point(347, 15);
		((Control)label9).Location = location;
		((Control)Label23).Name = "Label23";
		Label label10 = Label23;
		size = new Size(72, 12);
		((Control)label10).Size = size;
		((Control)Label23).TabIndex = 33;
		Label23.Text = "効果音トラック";
		Label22.AutoSize = true;
		((Control)Label22).Font = new Font("MS UI Gothic", 9f, (FontStyle)0, (GraphicsUnit)3, (byte)128);
		Label label11 = Label22;
		location = new Point(257, 15);
		((Control)label11).Location = location;
		((Control)Label22).Name = "Label22";
		Label label12 = Label22;
		size = new Size(61, 12);
		((Control)label12).Size = size;
		((Control)Label22).TabIndex = 32;
		Label22.Text = "BGMトラック";
		((TextBoxBase)TextBox_ROM情報_タイトル).BackColor = Color.WhiteSmoke;
		TextBox textBox_ROM情報_タイトル = TextBox_ROM情報_タイトル;
		location = new Point(8, 30);
		((Control)textBox_ROM情報_タイトル).Location = location;
		((Control)TextBox_ROM情報_タイトル).Name = "TextBox_ROM情報_タイトル";
		((TextBoxBase)TextBox_ROM情報_タイトル).ReadOnly = true;
		TextBox textBox_ROM情報_タイトル2 = TextBox_ROM情報_タイトル;
		size = new Size(227, 19);
		((Control)textBox_ROM情報_タイトル2).Size = size;
		((Control)TextBox_ROM情報_タイトル).TabIndex = 1;
		((Control)TextBox_ROM情報_タイトル).Tag = "";
		Label1.AutoSize = true;
		Label label13 = Label1;
		location = new Point(99, 15);
		((Control)label13).Location = location;
		((Control)Label1).Name = "Label1";
		Label label14 = Label1;
		size = new Size(40, 12);
		((Control)label14).Size = size;
		((Control)Label1).TabIndex = 21;
		Label1.Text = "タイトル";
		((Control)GroupBox3).Controls.Add((Control)(object)TextBox_曲数);
		((Control)GroupBox3).Controls.Add((Control)(object)Label15);
		((Control)GroupBox3).Controls.Add((Control)(object)Label11);
		((Control)GroupBox3).Controls.Add((Control)(object)TextBox_TMC);
		((Control)GroupBox3).Controls.Add((Control)(object)Label8);
		((Control)GroupBox3).Controls.Add((Control)(object)TextBox_TMA);
		((Control)GroupBox3).Controls.Add((Control)(object)TextBox_GBSサイズ);
		((Control)GroupBox3).Controls.Add((Control)(object)Label4);
		((Control)GroupBox3).Controls.Add((Control)(object)Label2);
		((Control)GroupBox3).Controls.Add((Control)(object)TextBox_開始曲);
		((Control)GroupBox3).Controls.Add((Control)(object)Label10);
		((Control)GroupBox3).Controls.Add((Control)(object)TextBox_VER);
		((Control)GroupBox3).Controls.Add((Control)(object)Label9);
		((Control)GroupBox3).Controls.Add((Control)(object)TextBox_stak);
		((Control)GroupBox3).Controls.Add((Control)(object)スタック);
		((Control)GroupBox3).Controls.Add((Control)(object)TextBox_load);
		((Control)GroupBox3).Controls.Add((Control)(object)TextBox_init);
		((Control)GroupBox3).Controls.Add((Control)(object)Label7);
		((Control)GroupBox3).Controls.Add((Control)(object)TextBox_play);
		((Control)GroupBox3).Controls.Add((Control)(object)Label6);
		((Control)GroupBox3).Controls.Add((Control)(object)Label5);
		GroupBox groupBox3 = GroupBox3;
		location = new Point(6, 55);
		((Control)groupBox3).Location = location;
		((Control)GroupBox3).Name = "GroupBox3";
		GroupBox groupBox4 = GroupBox3;
		size = new Size(421, 95);
		((Control)groupBox4).Size = size;
		((Control)GroupBox3).TabIndex = 31;
		GroupBox3.TabStop = false;
		GroupBox3.Text = "ヘッダー内容";
		((TextBoxBase)TextBox_曲数).BackColor = Color.WhiteSmoke;
		TextBox textBox_曲数 = TextBox_曲数;
		location = new Point(150, 18);
		((Control)textBox_曲数).Location = location;
		((Control)TextBox_曲数).Name = "TextBox_曲数";
		((TextBoxBase)TextBox_曲数).ReadOnly = true;
		TextBox textBox_曲数2 = TextBox_曲数;
		size = new Size(40, 19);
		((Control)textBox_曲数2).Size = size;
		((Control)TextBox_曲数).TabIndex = 48;
		TextBox_曲数.TextAlign = (HorizontalAlignment)2;
		Label15.AutoSize = true;
		Label label15 = Label15;
		location = new Point(115, 21);
		((Control)label15).Location = location;
		((Control)Label15).Name = "Label15";
		Label label16 = Label15;
		size = new Size(29, 12);
		((Control)label16).Size = size;
		((Control)Label15).TabIndex = 47;
		Label15.Text = "曲数";
		Label11.AutoSize = true;
		Label label17 = Label11;
		location = new Point(115, 71);
		((Control)label17).Location = location;
		((Control)Label11).Name = "Label11";
		Label label18 = Label11;
		size = new Size(29, 12);
		((Control)label18).Size = size;
		((Control)Label11).TabIndex = 46;
		Label11.Text = "TMC";
		((TextBoxBase)TextBox_TMC).BackColor = Color.WhiteSmoke;
		TextBox textBox_TMC = TextBox_TMC;
		location = new Point(150, 68);
		((Control)textBox_TMC).Location = location;
		((Control)TextBox_TMC).Name = "TextBox_TMC";
		((TextBoxBase)TextBox_TMC).ReadOnly = true;
		TextBox textBox_TMC2 = TextBox_TMC;
		size = new Size(40, 19);
		((Control)textBox_TMC2).Size = size;
		((Control)TextBox_TMC).TabIndex = 45;
		TextBox_TMC.TextAlign = (HorizontalAlignment)2;
		Label8.AutoSize = true;
		Label label19 = Label8;
		location = new Point(14, 71);
		((Control)label19).Location = location;
		((Control)Label8).Name = "Label8";
		Label label20 = Label8;
		size = new Size(29, 12);
		((Control)label20).Size = size;
		((Control)Label8).TabIndex = 44;
		Label8.Text = "TMA";
		((TextBoxBase)TextBox_TMA).BackColor = Color.WhiteSmoke;
		TextBox textBox_TMA = TextBox_TMA;
		location = new Point(50, 68);
		((Control)textBox_TMA).Location = location;
		((Control)TextBox_TMA).Name = "TextBox_TMA";
		((TextBoxBase)TextBox_TMA).ReadOnly = true;
		TextBox textBox_TMA2 = TextBox_TMA;
		size = new Size(40, 19);
		((Control)textBox_TMA2).Size = size;
		((Control)TextBox_TMA).TabIndex = 43;
		TextBox_TMA.TextAlign = (HorizontalAlignment)2;
		((TextBoxBase)TextBox_GBSサイズ).BackColor = Color.WhiteSmoke;
		TextBox textBox_GBSサイズ = TextBox_GBSサイズ;
		location = new Point(350, 18);
		((Control)textBox_GBSサイズ).Location = location;
		((Control)TextBox_GBSサイズ).Name = "TextBox_GBSサイズ";
		((TextBoxBase)TextBox_GBSサイズ).ReadOnly = true;
		TextBox textBox_GBSサイズ2 = TextBox_GBSサイズ;
		size = new Size(40, 19);
		((Control)textBox_GBSサイズ2).Size = size;
		((Control)TextBox_GBSサイズ).TabIndex = 8;
		((Control)TextBox_GBSサイズ).Tag = "";
		TextBox_GBSサイズ.TextAlign = (HorizontalAlignment)2;
		Label4.AutoSize = true;
		Label label21 = Label4;
		location = new Point(310, 21);
		((Control)label21).Location = location;
		((Control)Label4).Name = "Label4";
		Label label22 = Label4;
		size = new Size(34, 12);
		((Control)label22).Size = size;
		((Control)Label4).TabIndex = 26;
		Label4.Text = "サイズ";
		Label2.AutoSize = true;
		Label label23 = Label2;
		location = new Point(392, 25);
		((Control)label23).Location = location;
		((Control)Label2).Name = "Label2";
		Label label24 = Label2;
		size = new Size(23, 12);
		((Control)label24).Size = size;
		((Control)Label2).TabIndex = 27;
		Label2.Text = "hex";
		((TextBoxBase)TextBox_開始曲).BackColor = Color.WhiteSmoke;
		TextBox textBox_開始曲 = TextBox_開始曲;
		location = new Point(250, 18);
		((Control)textBox_開始曲).Location = location;
		((Control)TextBox_開始曲).Name = "TextBox_開始曲";
		((TextBoxBase)TextBox_開始曲).ReadOnly = true;
		TextBox textBox_開始曲2 = TextBox_開始曲;
		size = new Size(40, 19);
		((Control)textBox_開始曲2).Size = size;
		((Control)TextBox_開始曲).TabIndex = 31;
		TextBox_開始曲.TextAlign = (HorizontalAlignment)2;
		Label10.AutoSize = true;
		Label label25 = Label10;
		location = new Point(203, 21);
		((Control)label25).Location = location;
		((Control)Label10).Name = "Label10";
		Label label26 = Label10;
		size = new Size(41, 12);
		((Control)label26).Size = size;
		((Control)Label10).TabIndex = 30;
		Label10.Text = "開始曲";
		((TextBoxBase)TextBox_VER).BackColor = Color.WhiteSmoke;
		TextBox textBox_VER = TextBox_VER;
		location = new Point(50, 18);
		((Control)textBox_VER).Location = location;
		((Control)TextBox_VER).Name = "TextBox_VER";
		((TextBoxBase)TextBox_VER).ReadOnly = true;
		TextBox textBox_VER2 = TextBox_VER;
		size = new Size(40, 19);
		((Control)textBox_VER2).Size = size;
		((Control)TextBox_VER).TabIndex = 29;
		TextBox_VER.TextAlign = (HorizontalAlignment)2;
		Label9.AutoSize = true;
		Label label27 = Label9;
		location = new Point(21, 21);
		((Control)label27).Location = location;
		((Control)Label9).Name = "Label9";
		Label label28 = Label9;
		size = new Size(23, 12);
		((Control)label28).Size = size;
		((Control)Label9).TabIndex = 28;
		Label9.Text = "Ver";
		((TextBoxBase)TextBox_stak).BackColor = Color.WhiteSmoke;
		TextBox textBox_stak = TextBox_stak;
		location = new Point(350, 43);
		((Control)textBox_stak).Location = location;
		((Control)TextBox_stak).Name = "TextBox_stak";
		((TextBoxBase)TextBox_stak).ReadOnly = true;
		TextBox textBox_stak2 = TextBox_stak;
		size = new Size(40, 19);
		((Control)textBox_stak2).Size = size;
		((Control)TextBox_stak).TabIndex = 7;
		((Control)TextBox_stak).Tag = "";
		TextBox_stak.TextAlign = (HorizontalAlignment)2;
		スタック.AutoSize = true;
		Label obj7 = スタック;
		location = new Point(307, 46);
		((Control)obj7).Location = location;
		((Control)スタック).Name = "スタック";
		Label obj8 = スタック;
		size = new Size(37, 12);
		((Control)obj8).Size = size;
		((Control)スタック).TabIndex = 25;
		スタック.Text = "スタック";
		((TextBoxBase)TextBox_load).BackColor = Color.WhiteSmoke;
		TextBox textBox_load = TextBox_load;
		location = new Point(50, 43);
		((Control)textBox_load).Location = location;
		((Control)TextBox_load).Name = "TextBox_load";
		((TextBoxBase)TextBox_load).ReadOnly = true;
		TextBox textBox_load2 = TextBox_load;
		size = new Size(40, 19);
		((Control)textBox_load2).Size = size;
		((Control)TextBox_load).TabIndex = 4;
		((Control)TextBox_load).Tag = "";
		TextBox_load.TextAlign = (HorizontalAlignment)2;
		((TextBoxBase)TextBox_init).BackColor = Color.WhiteSmoke;
		TextBox textBox_init = TextBox_init;
		location = new Point(150, 43);
		((Control)textBox_init).Location = location;
		((Control)TextBox_init).Name = "TextBox_init";
		((TextBoxBase)TextBox_init).ReadOnly = true;
		TextBox textBox_init2 = TextBox_init;
		size = new Size(40, 19);
		((Control)textBox_init2).Size = size;
		((Control)TextBox_init).TabIndex = 5;
		((Control)TextBox_init).Tag = "";
		TextBox_init.TextAlign = (HorizontalAlignment)2;
		Label7.AutoSize = true;
		Label label29 = Label7;
		location = new Point(211, 46);
		((Control)label29).Location = location;
		((Control)Label7).Name = "Label7";
		Label label30 = Label7;
		size = new Size(33, 12);
		((Control)label30).Size = size;
		((Control)Label7).TabIndex = 24;
		Label7.Text = "PLAY";
		((TextBoxBase)TextBox_play).BackColor = Color.WhiteSmoke;
		TextBox textBox_play = TextBox_play;
		location = new Point(250, 43);
		((Control)textBox_play).Location = location;
		((Control)TextBox_play).Name = "TextBox_play";
		((TextBoxBase)TextBox_play).ReadOnly = true;
		TextBox textBox_play2 = TextBox_play;
		size = new Size(40, 19);
		((Control)textBox_play2).Size = size;
		((Control)TextBox_play).TabIndex = 6;
		((Control)TextBox_play).Tag = "";
		TextBox_play.TextAlign = (HorizontalAlignment)2;
		Label6.AutoSize = true;
		Label label31 = Label6;
		location = new Point(118, 46);
		((Control)label31).Location = location;
		((Control)Label6).Name = "Label6";
		Label label32 = Label6;
		size = new Size(26, 12);
		((Control)label32).Size = size;
		((Control)Label6).TabIndex = 23;
		Label6.Text = "INIT";
		Label5.AutoSize = true;
		((Control)Label5).Font = new Font("MS UI Gothic", 9f, (FontStyle)0, (GraphicsUnit)3, (byte)128);
		Label label33 = Label5;
		location = new Point(9, 46);
		((Control)label33).Location = location;
		((Control)Label5).Name = "Label5";
		Label label34 = Label5;
		size = new Size(35, 12);
		((Control)label34).Size = size;
		((Control)Label5).TabIndex = 22;
		Label5.Text = "LOAD";
		((Control)Button_GBS保存).Enabled = false;
		Button button_GBS保存 = Button_GBS保存;
		location = new Point(303, 383);
		((Control)button_GBS保存).Location = location;
		((Control)Button_GBS保存).Name = "Button_GBS保存";
		Button button_GBS保存2 = Button_GBS保存;
		size = new Size(130, 40);
		((Control)button_GBS保存2).Size = size;
		((Control)Button_GBS保存).TabIndex = 10;
		((Control)Button_GBS保存).Tag = "11";
		((ButtonBase)Button_GBS保存).Text = "GBSファイル保存";
		((ButtonBase)Button_GBS保存).UseVisualStyleBackColor = true;
		((TextBoxBase)TextBox_コメント).BackColor = Color.WhiteSmoke;
		TextBox textBox_コメント = TextBox_コメント;
		location = new Point(6, 429);
		((Control)textBox_コメント).Location = location;
		((Control)TextBox_コメント).Name = "TextBox_コメント";
		((TextBoxBase)TextBox_コメント).ReadOnly = true;
		TextBox textBox_コメント2 = TextBox_コメント;
		size = new Size(433, 19);
		((Control)textBox_コメント2).Size = size;
		((Control)TextBox_コメント).TabIndex = 30;
		((Control)TextBox_コメント).Tag = "4";
		((Control)TabPage2).Controls.Add((Control)(object)GroupBox7);
		((Control)TabPage2).Controls.Add((Control)(object)GroupBox_hes情報);
		((Control)TabPage2).Controls.Add((Control)(object)GroupBox_曲順編集);
		((Control)TabPage2).Controls.Add((Control)(object)GroupBox_現在曲順番);
		((Control)TabPage2).Controls.Add((Control)(object)GroupBox_HES読込);
		TabPage tabPage4 = TabPage2;
		location = new Point(4, 21);
		tabPage4.Location = location;
		((Control)TabPage2).Name = "TabPage2";
		TabPage tabPage5 = TabPage2;
		((Padding)(ref padding))._002Ector(3);
		((Control)tabPage5).Padding = padding;
		TabPage tabPage6 = TabPage2;
		size = new Size(445, 454);
		((Control)tabPage6).Size = size;
		TabPage2.TabIndex = 1;
		TabPage2.Text = "BGM 曲順カスタマイズ";
		TabPage2.UseVisualStyleBackColor = true;
		((Control)GroupBox7).Controls.Add((Control)(object)Label90);
		GroupBox groupBox5 = GroupBox7;
		location = new Point(6, 6);
		((Control)groupBox5).Location = location;
		((Control)GroupBox7).Name = "GroupBox7";
		GroupBox groupBox6 = GroupBox7;
		size = new Size(114, 46);
		((Control)groupBox6).Size = size;
		((Control)GroupBox7).TabIndex = 12;
		GroupBox7.TabStop = false;
		GroupBox7.Text = "詳細";
		Label90.AutoSize = true;
		Label label35 = Label90;
		location = new Point(6, 15);
		((Control)label35).Location = location;
		((Control)Label90).Name = "Label90";
		Label label36 = Label90;
		size = new Size(97, 24);
		((Control)label36).Size = size;
		((Control)Label90).TabIndex = 0;
		Label90.Text = "BGMの曲順を変更\r\nすることができます。\r\n";
		((Control)GroupBox_hes情報).Controls.Add((Control)(object)TextBox_BGM_効果音数);
		((Control)GroupBox_hes情報).Controls.Add((Control)(object)Label88);
		((Control)GroupBox_hes情報).Controls.Add((Control)(object)TextBox_BGM_BGM数);
		((Control)GroupBox_hes情報).Controls.Add((Control)(object)Label87);
		((Control)GroupBox_hes情報).Controls.Add((Control)(object)TextBox_BGM_タイトル);
		((Control)GroupBox_hes情報).Controls.Add((Control)(object)Label24);
		((Control)GroupBox_hes情報).Enabled = false;
		GroupBox groupBox_hes情報 = GroupBox_hes情報;
		location = new Point(6, 58);
		((Control)groupBox_hes情報).Location = location;
		((Control)GroupBox_hes情報).Name = "GroupBox_hes情報";
		GroupBox groupBox_hes情報2 = GroupBox_hes情報;
		size = new Size(433, 44);
		((Control)groupBox_hes情報2).Size = size;
		((Control)GroupBox_hes情報).TabIndex = 9;
		GroupBox_hes情報.TabStop = false;
		GroupBox_hes情報.Text = "GBS情報";
		((TextBoxBase)TextBox_BGM_効果音数).BackColor = Color.WhiteSmoke;
		TextBox textBox_BGM_効果音数 = TextBox_BGM_効果音数;
		location = new Point(383, 18);
		((Control)textBox_BGM_効果音数).Location = location;
		((Control)TextBox_BGM_効果音数).Name = "TextBox_BGM_効果音数";
		((TextBoxBase)TextBox_BGM_効果音数).ReadOnly = true;
		TextBox textBox_BGM_効果音数2 = TextBox_BGM_効果音数;
		size = new Size(40, 19);
		((Control)textBox_BGM_効果音数2).Size = size;
		((Control)TextBox_BGM_効果音数).TabIndex = 5;
		Label88.AutoSize = true;
		Label label37 = Label88;
		location = new Point(324, 21);
		((Control)label37).Location = location;
		((Control)Label88).Name = "Label88";
		Label label38 = Label88;
		size = new Size(53, 12);
		((Control)label38).Size = size;
		((Control)Label88).TabIndex = 4;
		Label88.Text = "効果音数";
		((TextBoxBase)TextBox_BGM_BGM数).BackColor = Color.WhiteSmoke;
		TextBox textBox_BGM_BGM数 = TextBox_BGM_BGM数;
		location = new Point(278, 18);
		((Control)textBox_BGM_BGM数).Location = location;
		((Control)TextBox_BGM_BGM数).Name = "TextBox_BGM_BGM数";
		((TextBoxBase)TextBox_BGM_BGM数).ReadOnly = true;
		TextBox textBox_BGM_BGM数2 = TextBox_BGM_BGM数;
		size = new Size(40, 19);
		((Control)textBox_BGM_BGM数2).Size = size;
		((Control)TextBox_BGM_BGM数).TabIndex = 3;
		Label87.AutoSize = true;
		Label label39 = Label87;
		location = new Point(230, 21);
		((Control)label39).Location = location;
		((Control)Label87).Name = "Label87";
		Label label40 = Label87;
		size = new Size(42, 12);
		((Control)label40).Size = size;
		((Control)Label87).TabIndex = 2;
		Label87.Text = "BGM数";
		((TextBoxBase)TextBox_BGM_タイトル).BackColor = Color.WhiteSmoke;
		TextBox textBox_BGM_タイトル = TextBox_BGM_タイトル;
		location = new Point(52, 18);
		((Control)textBox_BGM_タイトル).Location = location;
		((Control)TextBox_BGM_タイトル).Name = "TextBox_BGM_タイトル";
		((TextBoxBase)TextBox_BGM_タイトル).ReadOnly = true;
		TextBox textBox_BGM_タイトル2 = TextBox_BGM_タイトル;
		size = new Size(172, 19);
		((Control)textBox_BGM_タイトル2).Size = size;
		((Control)TextBox_BGM_タイトル).TabIndex = 1;
		Label24.AutoSize = true;
		Label label41 = Label24;
		location = new Point(6, 21);
		((Control)label41).Location = location;
		((Control)Label24).Name = "Label24";
		Label label42 = Label24;
		size = new Size(40, 12);
		((Control)label42).Size = size;
		((Control)Label24).TabIndex = 0;
		Label24.Text = "タイトル";
		((Control)GroupBox_曲順編集).Controls.Add((Control)(object)Button_クリア);
		((Control)GroupBox_曲順編集).Controls.Add((Control)(object)Label92);
		((Control)GroupBox_曲順編集).Controls.Add((Control)(object)Button_保存);
		((Control)GroupBox_曲順編集).Controls.Add((Control)(object)ListView_可能BGM);
		((Control)GroupBox_曲順編集).Controls.Add((Control)(object)TextBox60);
		((Control)GroupBox_曲順編集).Controls.Add((Control)(object)TextBox45);
		((Control)GroupBox_曲順編集).Controls.Add((Control)(object)TextBox30);
		((Control)GroupBox_曲順編集).Controls.Add((Control)(object)TextBox15);
		((Control)GroupBox_曲順編集).Controls.Add((Control)(object)TextBox59);
		((Control)GroupBox_曲順編集).Controls.Add((Control)(object)TextBox44);
		((Control)GroupBox_曲順編集).Controls.Add((Control)(object)TextBox29);
		((Control)GroupBox_曲順編集).Controls.Add((Control)(object)TextBox14);
		((Control)GroupBox_曲順編集).Controls.Add((Control)(object)TextBox58);
		((Control)GroupBox_曲順編集).Controls.Add((Control)(object)TextBox43);
		((Control)GroupBox_曲順編集).Controls.Add((Control)(object)TextBox28);
		((Control)GroupBox_曲順編集).Controls.Add((Control)(object)TextBox13);
		((Control)GroupBox_曲順編集).Controls.Add((Control)(object)TextBox57);
		((Control)GroupBox_曲順編集).Controls.Add((Control)(object)TextBox42);
		((Control)GroupBox_曲順編集).Controls.Add((Control)(object)TextBox27);
		((Control)GroupBox_曲順編集).Controls.Add((Control)(object)TextBox12);
		((Control)GroupBox_曲順編集).Controls.Add((Control)(object)TextBox56);
		((Control)GroupBox_曲順編集).Controls.Add((Control)(object)TextBox41);
		((Control)GroupBox_曲順編集).Controls.Add((Control)(object)TextBox26);
		((Control)GroupBox_曲順編集).Controls.Add((Control)(object)TextBox11);
		((Control)GroupBox_曲順編集).Controls.Add((Control)(object)TextBox55);
		((Control)GroupBox_曲順編集).Controls.Add((Control)(object)TextBox40);
		((Control)GroupBox_曲順編集).Controls.Add((Control)(object)TextBox25);
		((Control)GroupBox_曲順編集).Controls.Add((Control)(object)TextBox10);
		((Control)GroupBox_曲順編集).Controls.Add((Control)(object)TextBox54);
		((Control)GroupBox_曲順編集).Controls.Add((Control)(object)TextBox39);
		((Control)GroupBox_曲順編集).Controls.Add((Control)(object)TextBox24);
		((Control)GroupBox_曲順編集).Controls.Add((Control)(object)TextBox9);
		((Control)GroupBox_曲順編集).Controls.Add((Control)(object)TextBox53);
		((Control)GroupBox_曲順編集).Controls.Add((Control)(object)TextBox38);
		((Control)GroupBox_曲順編集).Controls.Add((Control)(object)TextBox23);
		((Control)GroupBox_曲順編集).Controls.Add((Control)(object)TextBox8);
		((Control)GroupBox_曲順編集).Controls.Add((Control)(object)TextBox52);
		((Control)GroupBox_曲順編集).Controls.Add((Control)(object)TextBox37);
		((Control)GroupBox_曲順編集).Controls.Add((Control)(object)TextBox22);
		((Control)GroupBox_曲順編集).Controls.Add((Control)(object)TextBox7);
		((Control)GroupBox_曲順編集).Controls.Add((Control)(object)TextBox51);
		((Control)GroupBox_曲順編集).Controls.Add((Control)(object)TextBox36);
		((Control)GroupBox_曲順編集).Controls.Add((Control)(object)TextBox21);
		((Control)GroupBox_曲順編集).Controls.Add((Control)(object)TextBox6);
		((Control)GroupBox_曲順編集).Controls.Add((Control)(object)TextBox50);
		((Control)GroupBox_曲順編集).Controls.Add((Control)(object)TextBox35);
		((Control)GroupBox_曲順編集).Controls.Add((Control)(object)TextBox20);
		((Control)GroupBox_曲順編集).Controls.Add((Control)(object)TextBox5);
		((Control)GroupBox_曲順編集).Controls.Add((Control)(object)TextBox49);
		((Control)GroupBox_曲順編集).Controls.Add((Control)(object)TextBox34);
		((Control)GroupBox_曲順編集).Controls.Add((Control)(object)TextBox19);
		((Control)GroupBox_曲順編集).Controls.Add((Control)(object)TextBox4);
		((Control)GroupBox_曲順編集).Controls.Add((Control)(object)TextBox48);
		((Control)GroupBox_曲順編集).Controls.Add((Control)(object)TextBox33);
		((Control)GroupBox_曲順編集).Controls.Add((Control)(object)TextBox18);
		((Control)GroupBox_曲順編集).Controls.Add((Control)(object)TextBox3);
		((Control)GroupBox_曲順編集).Controls.Add((Control)(object)TextBox47);
		((Control)GroupBox_曲順編集).Controls.Add((Control)(object)TextBox32);
		((Control)GroupBox_曲順編集).Controls.Add((Control)(object)TextBox17);
		((Control)GroupBox_曲順編集).Controls.Add((Control)(object)TextBox2);
		((Control)GroupBox_曲順編集).Controls.Add((Control)(object)TextBox46);
		((Control)GroupBox_曲順編集).Controls.Add((Control)(object)TextBox31);
		((Control)GroupBox_曲順編集).Controls.Add((Control)(object)TextBox16);
		((Control)GroupBox_曲順編集).Controls.Add((Control)(object)TextBox1);
		((Control)GroupBox_曲順編集).Controls.Add((Control)(object)Label98);
		((Control)GroupBox_曲順編集).Controls.Add((Control)(object)Label96);
		((Control)GroupBox_曲順編集).Controls.Add((Control)(object)Label94);
		((Control)GroupBox_曲順編集).Controls.Add((Control)(object)Label89);
		((Control)GroupBox_曲順編集).Controls.Add((Control)(object)Label26);
		((Control)GroupBox_曲順編集).Controls.Add((Control)(object)Label56);
		((Control)GroupBox_曲順編集).Controls.Add((Control)(object)Label34);
		((Control)GroupBox_曲順編集).Controls.Add((Control)(object)Label97);
		((Control)GroupBox_曲順編集).Controls.Add((Control)(object)Label95);
		((Control)GroupBox_曲順編集).Controls.Add((Control)(object)Label93);
		((Control)GroupBox_曲順編集).Controls.Add((Control)(object)Label25);
		((Control)GroupBox_曲順編集).Controls.Add((Control)(object)Label57);
		((Control)GroupBox_曲順編集).Controls.Add((Control)(object)Label41);
		((Control)GroupBox_曲順編集).Controls.Add((Control)(object)Label58);
		((Control)GroupBox_曲順編集).Controls.Add((Control)(object)Label28);
		((Control)GroupBox_曲順編集).Controls.Add((Control)(object)Label59);
		((Control)GroupBox_曲順編集).Controls.Add((Control)(object)Label42);
		((Control)GroupBox_曲順編集).Controls.Add((Control)(object)Label60);
		((Control)GroupBox_曲順編集).Controls.Add((Control)(object)Label35);
		((Control)GroupBox_曲順編集).Controls.Add((Control)(object)Label61);
		((Control)GroupBox_曲順編集).Controls.Add((Control)(object)Label43);
		((Control)GroupBox_曲順編集).Controls.Add((Control)(object)Label62);
		((Control)GroupBox_曲順編集).Controls.Add((Control)(object)Label30);
		((Control)GroupBox_曲順編集).Controls.Add((Control)(object)Label63);
		((Control)GroupBox_曲順編集).Controls.Add((Control)(object)Label44);
		((Control)GroupBox_曲順編集).Controls.Add((Control)(object)Label64);
		((Control)GroupBox_曲順編集).Controls.Add((Control)(object)Label36);
		((Control)GroupBox_曲順編集).Controls.Add((Control)(object)Label65);
		((Control)GroupBox_曲順編集).Controls.Add((Control)(object)Label45);
		((Control)GroupBox_曲順編集).Controls.Add((Control)(object)Label66);
		((Control)GroupBox_曲順編集).Controls.Add((Control)(object)Label27);
		((Control)GroupBox_曲順編集).Controls.Add((Control)(object)Label67);
		((Control)GroupBox_曲順編集).Controls.Add((Control)(object)Label46);
		((Control)GroupBox_曲順編集).Controls.Add((Control)(object)Label68);
		((Control)GroupBox_曲順編集).Controls.Add((Control)(object)Label37);
		((Control)GroupBox_曲順編集).Controls.Add((Control)(object)Label69);
		((Control)GroupBox_曲順編集).Controls.Add((Control)(object)Label47);
		((Control)GroupBox_曲順編集).Controls.Add((Control)(object)Label70);
		((Control)GroupBox_曲順編集).Controls.Add((Control)(object)Label31);
		((Control)GroupBox_曲順編集).Controls.Add((Control)(object)Label71);
		((Control)GroupBox_曲順編集).Controls.Add((Control)(object)Label48);
		((Control)GroupBox_曲順編集).Controls.Add((Control)(object)Label72);
		((Control)GroupBox_曲順編集).Controls.Add((Control)(object)Label38);
		((Control)GroupBox_曲順編集).Controls.Add((Control)(object)Label73);
		((Control)GroupBox_曲順編集).Controls.Add((Control)(object)Label49);
		((Control)GroupBox_曲順編集).Controls.Add((Control)(object)Label74);
		((Control)GroupBox_曲順編集).Controls.Add((Control)(object)Label50);
		((Control)GroupBox_曲順編集).Controls.Add((Control)(object)Label75);
		((Control)GroupBox_曲順編集).Controls.Add((Control)(object)Label85);
		((Control)GroupBox_曲順編集).Controls.Add((Control)(object)Label55);
		((Control)GroupBox_曲順編集).Controls.Add((Control)(object)Label32);
		((Control)GroupBox_曲順編集).Controls.Add((Control)(object)Label84);
		((Control)GroupBox_曲順編集).Controls.Add((Control)(object)Label76);
		((Control)GroupBox_曲順編集).Controls.Add((Control)(object)Label33);
		((Control)GroupBox_曲順編集).Controls.Add((Control)(object)Label51);
		((Control)GroupBox_曲順編集).Controls.Add((Control)(object)Label83);
		((Control)GroupBox_曲順編集).Controls.Add((Control)(object)Label77);
		((Control)GroupBox_曲順編集).Controls.Add((Control)(object)Label54);
		((Control)GroupBox_曲順編集).Controls.Add((Control)(object)Label39);
		((Control)GroupBox_曲順編集).Controls.Add((Control)(object)Label82);
		((Control)GroupBox_曲順編集).Controls.Add((Control)(object)Label78);
		((Control)GroupBox_曲順編集).Controls.Add((Control)(object)Label40);
		((Control)GroupBox_曲順編集).Controls.Add((Control)(object)Label52);
		((Control)GroupBox_曲順編集).Controls.Add((Control)(object)Label81);
		((Control)GroupBox_曲順編集).Controls.Add((Control)(object)Label79);
		((Control)GroupBox_曲順編集).Controls.Add((Control)(object)Label53);
		((Control)GroupBox_曲順編集).Controls.Add((Control)(object)Label80);
		((Control)GroupBox_曲順編集).Controls.Add((Control)(object)Label29);
		((Control)GroupBox_曲順編集).Enabled = false;
		GroupBox groupBox_曲順編集 = GroupBox_曲順編集;
		location = new Point(126, 108);
		((Control)groupBox_曲順編集).Location = location;
		((Control)GroupBox_曲順編集).Name = "GroupBox_曲順編集";
		GroupBox groupBox_曲順編集2 = GroupBox_曲順編集;
		size = new Size(313, 338);
		((Control)groupBox_曲順編集2).Size = size;
		((Control)GroupBox_曲順編集).TabIndex = 8;
		GroupBox_曲順編集.TabStop = false;
		GroupBox_曲順編集.Text = "BGM 曲順番編集";
		Button button_クリア = Button_クリア;
		location = new Point(174, 309);
		((Control)button_クリア).Location = location;
		((Control)Button_クリア).Name = "Button_クリア";
		Button button_クリア2 = Button_クリア;
		size = new Size(48, 23);
		((Control)button_クリア2).Size = size;
		((Control)Button_クリア).TabIndex = 11;
		((ButtonBase)Button_クリア).Text = "クリア";
		((ButtonBase)Button_クリア).UseVisualStyleBackColor = true;
		Label92.AutoSize = true;
		((Control)Label92).Font = new Font("MS UI Gothic", 8.25f, (FontStyle)0, (GraphicsUnit)3, (byte)128);
		Label label43 = Label92;
		location = new Point(12, 20);
		((Control)label43).Location = location;
		((Control)Label92).Name = "Label92";
		Label label44 = Label92;
		size = new Size(65, 11);
		((Control)label44).Size = size;
		((Control)Label92).TabIndex = 8;
		Label92.Text = "使用可能 No";
		Button button_保存 = Button_保存;
		location = new Point(228, 309);
		((Control)button_保存).Location = location;
		((Control)Button_保存).Name = "Button_保存";
		Button button_保存2 = Button_保存;
		size = new Size(79, 23);
		((Control)button_保存2).Size = size;
		((Control)Button_保存).TabIndex = 10;
		((ButtonBase)Button_保存).Text = "保存";
		((ButtonBase)Button_保存).UseVisualStyleBackColor = true;
		((Control)ListView_可能BGM).AllowDrop = true;
		ListView_可能BGM.BackColor = Color.WhiteSmoke;
		ListView listView_可能BGM = ListView_可能BGM;
		location = new Point(6, 31);
		((Control)listView_可能BGM).Location = location;
		((Control)ListView_可能BGM).Name = "ListView_可能BGM";
		ListView listView_可能BGM2 = ListView_可能BGM;
		size = new Size(77, 301);
		((Control)listView_可能BGM2).Size = size;
		((Control)ListView_可能BGM).TabIndex = 0;
		ListView_可能BGM.UseCompatibleStateImageBehavior = false;
		((Control)TextBox60).AllowDrop = true;
		TextBox textBox = TextBox60;
		location = new Point(282, 284);
		((Control)textBox).Location = location;
		((Control)TextBox60).Name = "TextBox60";
		TextBox textBox2 = TextBox60;
		size = new Size(25, 19);
		((Control)textBox2).Size = size;
		((Control)TextBox60).TabIndex = 7;
		((Control)TextBox45).AllowDrop = true;
		TextBox textBox3 = TextBox45;
		location = new Point(228, 284);
		((Control)textBox3).Location = location;
		((Control)TextBox45).Name = "TextBox45";
		TextBox textBox4 = TextBox45;
		size = new Size(25, 19);
		((Control)textBox4).Size = size;
		((Control)TextBox45).TabIndex = 7;
		((Control)TextBox30).AllowDrop = true;
		TextBox textBox5 = TextBox30;
		location = new Point(174, 284);
		((Control)textBox5).Location = location;
		((Control)TextBox30).Name = "TextBox30";
		TextBox textBox6 = TextBox30;
		size = new Size(25, 19);
		((Control)textBox6).Size = size;
		((Control)TextBox30).TabIndex = 7;
		((Control)TextBox15).AllowDrop = true;
		TextBox textBox7 = TextBox15;
		location = new Point(120, 284);
		((Control)textBox7).Location = location;
		((Control)TextBox15).Name = "TextBox15";
		TextBox textBox8 = TextBox15;
		size = new Size(25, 19);
		((Control)textBox8).Size = size;
		((Control)TextBox15).TabIndex = 7;
		((Control)TextBox59).AllowDrop = true;
		TextBox textBox9 = TextBox59;
		location = new Point(282, 266);
		((Control)textBox9).Location = location;
		((Control)TextBox59).Name = "TextBox59";
		TextBox textBox10 = TextBox59;
		size = new Size(25, 19);
		((Control)textBox10).Size = size;
		((Control)TextBox59).TabIndex = 7;
		((Control)TextBox44).AllowDrop = true;
		TextBox textBox11 = TextBox44;
		location = new Point(228, 266);
		((Control)textBox11).Location = location;
		((Control)TextBox44).Name = "TextBox44";
		TextBox textBox12 = TextBox44;
		size = new Size(25, 19);
		((Control)textBox12).Size = size;
		((Control)TextBox44).TabIndex = 7;
		((Control)TextBox29).AllowDrop = true;
		TextBox textBox13 = TextBox29;
		location = new Point(174, 266);
		((Control)textBox13).Location = location;
		((Control)TextBox29).Name = "TextBox29";
		TextBox textBox14 = TextBox29;
		size = new Size(25, 19);
		((Control)textBox14).Size = size;
		((Control)TextBox29).TabIndex = 7;
		((Control)TextBox14).AllowDrop = true;
		TextBox textBox15 = TextBox14;
		location = new Point(120, 266);
		((Control)textBox15).Location = location;
		((Control)TextBox14).Name = "TextBox14";
		TextBox textBox16 = TextBox14;
		size = new Size(25, 19);
		((Control)textBox16).Size = size;
		((Control)TextBox14).TabIndex = 7;
		((Control)TextBox58).AllowDrop = true;
		TextBox textBox17 = TextBox58;
		location = new Point(282, 248);
		((Control)textBox17).Location = location;
		((Control)TextBox58).Name = "TextBox58";
		TextBox textBox18 = TextBox58;
		size = new Size(25, 19);
		((Control)textBox18).Size = size;
		((Control)TextBox58).TabIndex = 7;
		((Control)TextBox43).AllowDrop = true;
		TextBox textBox19 = TextBox43;
		location = new Point(228, 248);
		((Control)textBox19).Location = location;
		((Control)TextBox43).Name = "TextBox43";
		TextBox textBox20 = TextBox43;
		size = new Size(25, 19);
		((Control)textBox20).Size = size;
		((Control)TextBox43).TabIndex = 7;
		((Control)TextBox28).AllowDrop = true;
		TextBox textBox21 = TextBox28;
		location = new Point(174, 248);
		((Control)textBox21).Location = location;
		((Control)TextBox28).Name = "TextBox28";
		TextBox textBox22 = TextBox28;
		size = new Size(25, 19);
		((Control)textBox22).Size = size;
		((Control)TextBox28).TabIndex = 7;
		((Control)TextBox13).AllowDrop = true;
		TextBox textBox23 = TextBox13;
		location = new Point(120, 248);
		((Control)textBox23).Location = location;
		((Control)TextBox13).Name = "TextBox13";
		TextBox textBox24 = TextBox13;
		size = new Size(25, 19);
		((Control)textBox24).Size = size;
		((Control)TextBox13).TabIndex = 7;
		((Control)TextBox57).AllowDrop = true;
		TextBox textBox25 = TextBox57;
		location = new Point(282, 230);
		((Control)textBox25).Location = location;
		((Control)TextBox57).Name = "TextBox57";
		TextBox textBox26 = TextBox57;
		size = new Size(25, 19);
		((Control)textBox26).Size = size;
		((Control)TextBox57).TabIndex = 7;
		((Control)TextBox42).AllowDrop = true;
		TextBox textBox27 = TextBox42;
		location = new Point(228, 230);
		((Control)textBox27).Location = location;
		((Control)TextBox42).Name = "TextBox42";
		TextBox textBox28 = TextBox42;
		size = new Size(25, 19);
		((Control)textBox28).Size = size;
		((Control)TextBox42).TabIndex = 7;
		((Control)TextBox27).AllowDrop = true;
		TextBox textBox29 = TextBox27;
		location = new Point(174, 230);
		((Control)textBox29).Location = location;
		((Control)TextBox27).Name = "TextBox27";
		TextBox textBox30 = TextBox27;
		size = new Size(25, 19);
		((Control)textBox30).Size = size;
		((Control)TextBox27).TabIndex = 7;
		((Control)TextBox12).AllowDrop = true;
		TextBox textBox31 = TextBox12;
		location = new Point(120, 230);
		((Control)textBox31).Location = location;
		((Control)TextBox12).Name = "TextBox12";
		TextBox textBox32 = TextBox12;
		size = new Size(25, 19);
		((Control)textBox32).Size = size;
		((Control)TextBox12).TabIndex = 7;
		((Control)TextBox56).AllowDrop = true;
		TextBox textBox33 = TextBox56;
		location = new Point(282, 212);
		((Control)textBox33).Location = location;
		((Control)TextBox56).Name = "TextBox56";
		TextBox textBox34 = TextBox56;
		size = new Size(25, 19);
		((Control)textBox34).Size = size;
		((Control)TextBox56).TabIndex = 7;
		((Control)TextBox41).AllowDrop = true;
		TextBox textBox35 = TextBox41;
		location = new Point(228, 212);
		((Control)textBox35).Location = location;
		((Control)TextBox41).Name = "TextBox41";
		TextBox textBox36 = TextBox41;
		size = new Size(25, 19);
		((Control)textBox36).Size = size;
		((Control)TextBox41).TabIndex = 7;
		((Control)TextBox26).AllowDrop = true;
		TextBox textBox37 = TextBox26;
		location = new Point(174, 212);
		((Control)textBox37).Location = location;
		((Control)TextBox26).Name = "TextBox26";
		TextBox textBox38 = TextBox26;
		size = new Size(25, 19);
		((Control)textBox38).Size = size;
		((Control)TextBox26).TabIndex = 7;
		((Control)TextBox11).AllowDrop = true;
		TextBox textBox39 = TextBox11;
		location = new Point(120, 212);
		((Control)textBox39).Location = location;
		((Control)TextBox11).Name = "TextBox11";
		TextBox textBox40 = TextBox11;
		size = new Size(25, 19);
		((Control)textBox40).Size = size;
		((Control)TextBox11).TabIndex = 7;
		((Control)TextBox55).AllowDrop = true;
		TextBox textBox41 = TextBox55;
		location = new Point(282, 194);
		((Control)textBox41).Location = location;
		((Control)TextBox55).Name = "TextBox55";
		TextBox textBox42 = TextBox55;
		size = new Size(25, 19);
		((Control)textBox42).Size = size;
		((Control)TextBox55).TabIndex = 7;
		((Control)TextBox40).AllowDrop = true;
		TextBox textBox43 = TextBox40;
		location = new Point(228, 194);
		((Control)textBox43).Location = location;
		((Control)TextBox40).Name = "TextBox40";
		TextBox textBox44 = TextBox40;
		size = new Size(25, 19);
		((Control)textBox44).Size = size;
		((Control)TextBox40).TabIndex = 7;
		((Control)TextBox25).AllowDrop = true;
		TextBox textBox45 = TextBox25;
		location = new Point(174, 194);
		((Control)textBox45).Location = location;
		((Control)TextBox25).Name = "TextBox25";
		TextBox textBox46 = TextBox25;
		size = new Size(25, 19);
		((Control)textBox46).Size = size;
		((Control)TextBox25).TabIndex = 7;
		((Control)TextBox10).AllowDrop = true;
		TextBox textBox47 = TextBox10;
		location = new Point(120, 194);
		((Control)textBox47).Location = location;
		((Control)TextBox10).Name = "TextBox10";
		TextBox textBox48 = TextBox10;
		size = new Size(25, 19);
		((Control)textBox48).Size = size;
		((Control)TextBox10).TabIndex = 7;
		((Control)TextBox54).AllowDrop = true;
		TextBox textBox49 = TextBox54;
		location = new Point(282, 176);
		((Control)textBox49).Location = location;
		((Control)TextBox54).Name = "TextBox54";
		TextBox textBox50 = TextBox54;
		size = new Size(25, 19);
		((Control)textBox50).Size = size;
		((Control)TextBox54).TabIndex = 7;
		((Control)TextBox39).AllowDrop = true;
		TextBox textBox51 = TextBox39;
		location = new Point(228, 176);
		((Control)textBox51).Location = location;
		((Control)TextBox39).Name = "TextBox39";
		TextBox textBox52 = TextBox39;
		size = new Size(25, 19);
		((Control)textBox52).Size = size;
		((Control)TextBox39).TabIndex = 7;
		((Control)TextBox24).AllowDrop = true;
		TextBox textBox53 = TextBox24;
		location = new Point(174, 176);
		((Control)textBox53).Location = location;
		((Control)TextBox24).Name = "TextBox24";
		TextBox textBox54 = TextBox24;
		size = new Size(25, 19);
		((Control)textBox54).Size = size;
		((Control)TextBox24).TabIndex = 7;
		((Control)TextBox9).AllowDrop = true;
		TextBox textBox55 = TextBox9;
		location = new Point(120, 176);
		((Control)textBox55).Location = location;
		((Control)TextBox9).Name = "TextBox9";
		TextBox textBox56 = TextBox9;
		size = new Size(25, 19);
		((Control)textBox56).Size = size;
		((Control)TextBox9).TabIndex = 7;
		((Control)TextBox53).AllowDrop = true;
		TextBox textBox57 = TextBox53;
		location = new Point(282, 158);
		((Control)textBox57).Location = location;
		((Control)TextBox53).Name = "TextBox53";
		TextBox textBox58 = TextBox53;
		size = new Size(25, 19);
		((Control)textBox58).Size = size;
		((Control)TextBox53).TabIndex = 7;
		((Control)TextBox38).AllowDrop = true;
		TextBox textBox59 = TextBox38;
		location = new Point(228, 158);
		((Control)textBox59).Location = location;
		((Control)TextBox38).Name = "TextBox38";
		TextBox textBox60 = TextBox38;
		size = new Size(25, 19);
		((Control)textBox60).Size = size;
		((Control)TextBox38).TabIndex = 7;
		((Control)TextBox23).AllowDrop = true;
		TextBox textBox61 = TextBox23;
		location = new Point(174, 158);
		((Control)textBox61).Location = location;
		((Control)TextBox23).Name = "TextBox23";
		TextBox textBox62 = TextBox23;
		size = new Size(25, 19);
		((Control)textBox62).Size = size;
		((Control)TextBox23).TabIndex = 7;
		((Control)TextBox8).AllowDrop = true;
		TextBox textBox63 = TextBox8;
		location = new Point(120, 158);
		((Control)textBox63).Location = location;
		((Control)TextBox8).Name = "TextBox8";
		TextBox textBox64 = TextBox8;
		size = new Size(25, 19);
		((Control)textBox64).Size = size;
		((Control)TextBox8).TabIndex = 7;
		((Control)TextBox52).AllowDrop = true;
		TextBox textBox65 = TextBox52;
		location = new Point(282, 140);
		((Control)textBox65).Location = location;
		((Control)TextBox52).Name = "TextBox52";
		TextBox textBox66 = TextBox52;
		size = new Size(25, 19);
		((Control)textBox66).Size = size;
		((Control)TextBox52).TabIndex = 7;
		((Control)TextBox37).AllowDrop = true;
		TextBox textBox67 = TextBox37;
		location = new Point(228, 140);
		((Control)textBox67).Location = location;
		((Control)TextBox37).Name = "TextBox37";
		TextBox textBox68 = TextBox37;
		size = new Size(25, 19);
		((Control)textBox68).Size = size;
		((Control)TextBox37).TabIndex = 7;
		((Control)TextBox22).AllowDrop = true;
		TextBox textBox69 = TextBox22;
		location = new Point(174, 140);
		((Control)textBox69).Location = location;
		((Control)TextBox22).Name = "TextBox22";
		TextBox textBox70 = TextBox22;
		size = new Size(25, 19);
		((Control)textBox70).Size = size;
		((Control)TextBox22).TabIndex = 7;
		((Control)TextBox7).AllowDrop = true;
		TextBox textBox71 = TextBox7;
		location = new Point(120, 140);
		((Control)textBox71).Location = location;
		((Control)TextBox7).Name = "TextBox7";
		TextBox textBox72 = TextBox7;
		size = new Size(25, 19);
		((Control)textBox72).Size = size;
		((Control)TextBox7).TabIndex = 7;
		((Control)TextBox51).AllowDrop = true;
		TextBox textBox73 = TextBox51;
		location = new Point(282, 122);
		((Control)textBox73).Location = location;
		((Control)TextBox51).Name = "TextBox51";
		TextBox textBox74 = TextBox51;
		size = new Size(25, 19);
		((Control)textBox74).Size = size;
		((Control)TextBox51).TabIndex = 7;
		((Control)TextBox36).AllowDrop = true;
		TextBox textBox75 = TextBox36;
		location = new Point(228, 122);
		((Control)textBox75).Location = location;
		((Control)TextBox36).Name = "TextBox36";
		TextBox textBox76 = TextBox36;
		size = new Size(25, 19);
		((Control)textBox76).Size = size;
		((Control)TextBox36).TabIndex = 7;
		((Control)TextBox21).AllowDrop = true;
		TextBox textBox77 = TextBox21;
		location = new Point(174, 122);
		((Control)textBox77).Location = location;
		((Control)TextBox21).Name = "TextBox21";
		TextBox textBox78 = TextBox21;
		size = new Size(25, 19);
		((Control)textBox78).Size = size;
		((Control)TextBox21).TabIndex = 7;
		((Control)TextBox6).AllowDrop = true;
		TextBox textBox79 = TextBox6;
		location = new Point(120, 122);
		((Control)textBox79).Location = location;
		((Control)TextBox6).Name = "TextBox6";
		TextBox textBox80 = TextBox6;
		size = new Size(25, 19);
		((Control)textBox80).Size = size;
		((Control)TextBox6).TabIndex = 7;
		((Control)TextBox50).AllowDrop = true;
		TextBox textBox81 = TextBox50;
		location = new Point(282, 104);
		((Control)textBox81).Location = location;
		((Control)TextBox50).Name = "TextBox50";
		TextBox textBox82 = TextBox50;
		size = new Size(25, 19);
		((Control)textBox82).Size = size;
		((Control)TextBox50).TabIndex = 7;
		((Control)TextBox35).AllowDrop = true;
		TextBox textBox83 = TextBox35;
		location = new Point(228, 104);
		((Control)textBox83).Location = location;
		((Control)TextBox35).Name = "TextBox35";
		TextBox textBox84 = TextBox35;
		size = new Size(25, 19);
		((Control)textBox84).Size = size;
		((Control)TextBox35).TabIndex = 7;
		((Control)TextBox20).AllowDrop = true;
		TextBox textBox85 = TextBox20;
		location = new Point(174, 104);
		((Control)textBox85).Location = location;
		((Control)TextBox20).Name = "TextBox20";
		TextBox textBox86 = TextBox20;
		size = new Size(25, 19);
		((Control)textBox86).Size = size;
		((Control)TextBox20).TabIndex = 7;
		((Control)TextBox5).AllowDrop = true;
		TextBox textBox87 = TextBox5;
		location = new Point(120, 104);
		((Control)textBox87).Location = location;
		((Control)TextBox5).Name = "TextBox5";
		TextBox textBox88 = TextBox5;
		size = new Size(25, 19);
		((Control)textBox88).Size = size;
		((Control)TextBox5).TabIndex = 7;
		((Control)TextBox49).AllowDrop = true;
		TextBox textBox89 = TextBox49;
		location = new Point(282, 86);
		((Control)textBox89).Location = location;
		((Control)TextBox49).Name = "TextBox49";
		TextBox textBox90 = TextBox49;
		size = new Size(25, 19);
		((Control)textBox90).Size = size;
		((Control)TextBox49).TabIndex = 7;
		((Control)TextBox34).AllowDrop = true;
		TextBox textBox91 = TextBox34;
		location = new Point(228, 86);
		((Control)textBox91).Location = location;
		((Control)TextBox34).Name = "TextBox34";
		TextBox textBox92 = TextBox34;
		size = new Size(25, 19);
		((Control)textBox92).Size = size;
		((Control)TextBox34).TabIndex = 7;
		((Control)TextBox19).AllowDrop = true;
		TextBox textBox93 = TextBox19;
		location = new Point(174, 86);
		((Control)textBox93).Location = location;
		((Control)TextBox19).Name = "TextBox19";
		TextBox textBox94 = TextBox19;
		size = new Size(25, 19);
		((Control)textBox94).Size = size;
		((Control)TextBox19).TabIndex = 7;
		((Control)TextBox4).AllowDrop = true;
		TextBox textBox95 = TextBox4;
		location = new Point(120, 86);
		((Control)textBox95).Location = location;
		((Control)TextBox4).Name = "TextBox4";
		TextBox textBox96 = TextBox4;
		size = new Size(25, 19);
		((Control)textBox96).Size = size;
		((Control)TextBox4).TabIndex = 7;
		((Control)TextBox48).AllowDrop = true;
		TextBox textBox97 = TextBox48;
		location = new Point(282, 68);
		((Control)textBox97).Location = location;
		((Control)TextBox48).Name = "TextBox48";
		TextBox textBox98 = TextBox48;
		size = new Size(25, 19);
		((Control)textBox98).Size = size;
		((Control)TextBox48).TabIndex = 7;
		((Control)TextBox33).AllowDrop = true;
		TextBox textBox99 = TextBox33;
		location = new Point(228, 68);
		((Control)textBox99).Location = location;
		((Control)TextBox33).Name = "TextBox33";
		TextBox textBox100 = TextBox33;
		size = new Size(25, 19);
		((Control)textBox100).Size = size;
		((Control)TextBox33).TabIndex = 7;
		((Control)TextBox18).AllowDrop = true;
		TextBox textBox101 = TextBox18;
		location = new Point(174, 68);
		((Control)textBox101).Location = location;
		((Control)TextBox18).Name = "TextBox18";
		TextBox textBox102 = TextBox18;
		size = new Size(25, 19);
		((Control)textBox102).Size = size;
		((Control)TextBox18).TabIndex = 7;
		((Control)TextBox3).AllowDrop = true;
		TextBox textBox103 = TextBox3;
		location = new Point(120, 68);
		((Control)textBox103).Location = location;
		((Control)TextBox3).Name = "TextBox3";
		TextBox textBox104 = TextBox3;
		size = new Size(25, 19);
		((Control)textBox104).Size = size;
		((Control)TextBox3).TabIndex = 7;
		((Control)TextBox47).AllowDrop = true;
		TextBox textBox105 = TextBox47;
		location = new Point(282, 50);
		((Control)textBox105).Location = location;
		((Control)TextBox47).Name = "TextBox47";
		TextBox textBox106 = TextBox47;
		size = new Size(25, 19);
		((Control)textBox106).Size = size;
		((Control)TextBox47).TabIndex = 7;
		((Control)TextBox32).AllowDrop = true;
		TextBox textBox107 = TextBox32;
		location = new Point(228, 50);
		((Control)textBox107).Location = location;
		((Control)TextBox32).Name = "TextBox32";
		TextBox textBox108 = TextBox32;
		size = new Size(25, 19);
		((Control)textBox108).Size = size;
		((Control)TextBox32).TabIndex = 7;
		((Control)TextBox17).AllowDrop = true;
		TextBox textBox109 = TextBox17;
		location = new Point(174, 50);
		((Control)textBox109).Location = location;
		((Control)TextBox17).Name = "TextBox17";
		TextBox textBox110 = TextBox17;
		size = new Size(25, 19);
		((Control)textBox110).Size = size;
		((Control)TextBox17).TabIndex = 7;
		((Control)TextBox2).AllowDrop = true;
		TextBox textBox111 = TextBox2;
		location = new Point(120, 50);
		((Control)textBox111).Location = location;
		((Control)TextBox2).Name = "TextBox2";
		TextBox textBox112 = TextBox2;
		size = new Size(25, 19);
		((Control)textBox112).Size = size;
		((Control)TextBox2).TabIndex = 7;
		((Control)TextBox46).AllowDrop = true;
		TextBox textBox113 = TextBox46;
		location = new Point(282, 32);
		((Control)textBox113).Location = location;
		((Control)TextBox46).Name = "TextBox46";
		TextBox textBox114 = TextBox46;
		size = new Size(25, 19);
		((Control)textBox114).Size = size;
		((Control)TextBox46).TabIndex = 7;
		((Control)TextBox31).AllowDrop = true;
		TextBox textBox115 = TextBox31;
		location = new Point(228, 32);
		((Control)textBox115).Location = location;
		((Control)TextBox31).Name = "TextBox31";
		TextBox textBox116 = TextBox31;
		size = new Size(25, 19);
		((Control)textBox116).Size = size;
		((Control)TextBox31).TabIndex = 7;
		((Control)TextBox16).AllowDrop = true;
		TextBox textBox117 = TextBox16;
		location = new Point(174, 32);
		((Control)textBox117).Location = location;
		((Control)TextBox16).Name = "TextBox16";
		TextBox textBox118 = TextBox16;
		size = new Size(25, 19);
		((Control)textBox118).Size = size;
		((Control)TextBox16).TabIndex = 7;
		((Control)TextBox1).AllowDrop = true;
		TextBox textBox119 = TextBox1;
		location = new Point(120, 32);
		((Control)textBox119).Location = location;
		((TextBoxBase)TextBox1).MaxLength = 3;
		((Control)TextBox1).Name = "TextBox1";
		TextBox textBox120 = TextBox1;
		size = new Size(25, 19);
		((Control)textBox120).Size = size;
		((Control)TextBox1).TabIndex = 7;
		Label98.AutoSize = true;
		((Control)Label98).Font = new Font("MS UI Gothic", 8.25f, (FontStyle)0, (GraphicsUnit)3, (byte)128);
		Label label45 = Label98;
		location = new Point(282, 18);
		((Control)label45).Location = location;
		((Control)Label98).Name = "Label98";
		Label label46 = Label98;
		size = new Size(27, 11);
		((Control)label46).Size = size;
		((Control)Label98).TabIndex = 6;
		Label98.Text = "BGM";
		Label96.AutoSize = true;
		((Control)Label96).Font = new Font("MS UI Gothic", 8.25f, (FontStyle)0, (GraphicsUnit)3, (byte)128);
		Label label47 = Label96;
		location = new Point(227, 18);
		((Control)label47).Location = location;
		((Control)Label96).Name = "Label96";
		Label label48 = Label96;
		size = new Size(27, 11);
		((Control)label48).Size = size;
		((Control)Label96).TabIndex = 6;
		Label96.Text = "BGM";
		Label94.AutoSize = true;
		((Control)Label94).Font = new Font("MS UI Gothic", 8.25f, (FontStyle)0, (GraphicsUnit)3, (byte)128);
		Label label49 = Label94;
		location = new Point(174, 18);
		((Control)label49).Location = location;
		((Control)Label94).Name = "Label94";
		Label label50 = Label94;
		size = new Size(27, 11);
		((Control)label50).Size = size;
		((Control)Label94).TabIndex = 6;
		Label94.Text = "BGM";
		Label89.AutoSize = true;
		((Control)Label89).Font = new Font("MS UI Gothic", 8.25f, (FontStyle)0, (GraphicsUnit)3, (byte)128);
		Label label51 = Label89;
		location = new Point(118, 18);
		((Control)label51).Location = location;
		((Control)Label89).Name = "Label89";
		Label label52 = Label89;
		size = new Size(27, 11);
		((Control)label52).Size = size;
		((Control)Label89).TabIndex = 6;
		Label89.Text = "BGM";
		Label26.AutoSize = true;
		Label label53 = Label26;
		location = new Point(97, 35);
		((Control)label53).Location = location;
		((Control)Label26).Name = "Label26";
		Label label54 = Label26;
		size = new Size(17, 12);
		((Control)label54).Size = size;
		((Control)Label26).TabIndex = 3;
		Label26.Text = "01";
		Label56.AutoSize = true;
		Label label55 = Label56;
		location = new Point(205, 35);
		((Control)label55).Location = location;
		((Control)Label56).Name = "Label56";
		Label label56 = Label56;
		size = new Size(17, 12);
		((Control)label56).Size = size;
		((Control)Label56).TabIndex = 3;
		Label56.Text = "31";
		Label34.AutoSize = true;
		Label label57 = Label34;
		location = new Point(97, 179);
		((Control)label57).Location = location;
		((Control)Label34).Name = "Label34";
		Label label58 = Label34;
		size = new Size(17, 12);
		((Control)label58).Size = size;
		((Control)Label34).TabIndex = 3;
		Label34.Text = "09";
		Label97.AutoSize = true;
		((Control)Label97).Font = new Font("MS UI Gothic", 8.25f, (FontStyle)0, (GraphicsUnit)3, (byte)128);
		Label label59 = Label97;
		location = new Point(259, 18);
		((Control)label59).Location = location;
		((Control)Label97).Name = "Label97";
		Label label60 = Label97;
		size = new Size(15, 11);
		((Control)label60).Size = size;
		((Control)Label97).TabIndex = 2;
		Label97.Text = "Tr";
		Label95.AutoSize = true;
		((Control)Label95).Font = new Font("MS UI Gothic", 8.25f, (FontStyle)0, (GraphicsUnit)3, (byte)128);
		Label label61 = Label95;
		location = new Point(204, 18);
		((Control)label61).Location = location;
		((Control)Label95).Name = "Label95";
		Label label62 = Label95;
		size = new Size(15, 11);
		((Control)label62).Size = size;
		((Control)Label95).TabIndex = 2;
		Label95.Text = "Tr";
		Label93.AutoSize = true;
		((Control)Label93).Font = new Font("MS UI Gothic", 8.25f, (FontStyle)0, (GraphicsUnit)3, (byte)128);
		Label label63 = Label93;
		location = new Point(151, 18);
		((Control)label63).Location = location;
		((Control)Label93).Name = "Label93";
		Label label64 = Label93;
		size = new Size(15, 11);
		((Control)label64).Size = size;
		((Control)Label93).TabIndex = 2;
		Label93.Text = "Tr";
		Label25.AutoSize = true;
		((Control)Label25).Font = new Font("MS UI Gothic", 8.25f, (FontStyle)0, (GraphicsUnit)3, (byte)128);
		Label label65 = Label25;
		location = new Point(95, 18);
		((Control)label65).Location = location;
		((Control)Label25).Name = "Label25";
		Label label66 = Label25;
		size = new Size(15, 11);
		((Control)label66).Size = size;
		((Control)Label25).TabIndex = 2;
		Label25.Text = "Tr";
		Label57.AutoSize = true;
		Label label67 = Label57;
		location = new Point(205, 179);
		((Control)label67).Location = location;
		((Control)Label57).Name = "Label57";
		Label label68 = Label57;
		size = new Size(17, 12);
		((Control)label68).Size = size;
		((Control)Label57).TabIndex = 3;
		Label57.Text = "39";
		Label41.AutoSize = true;
		Label label69 = Label41;
		location = new Point(151, 35);
		((Control)label69).Location = location;
		((Control)Label41).Name = "Label41";
		Label label70 = Label41;
		size = new Size(17, 12);
		((Control)label70).Size = size;
		((Control)Label41).TabIndex = 3;
		Label41.Text = "16";
		Label58.AutoSize = true;
		Label label71 = Label58;
		location = new Point(259, 35);
		((Control)label71).Location = location;
		((Control)Label58).Name = "Label58";
		Label label72 = Label58;
		size = new Size(17, 12);
		((Control)label72).Size = size;
		((Control)Label58).TabIndex = 3;
		Label58.Text = "46";
		Label28.AutoSize = true;
		Label label73 = Label28;
		location = new Point(97, 53);
		((Control)label73).Location = location;
		((Control)Label28).Name = "Label28";
		Label label74 = Label28;
		size = new Size(17, 12);
		((Control)label74).Size = size;
		((Control)Label28).TabIndex = 3;
		Label28.Text = "02";
		Label59.AutoSize = true;
		Label label75 = Label59;
		location = new Point(205, 53);
		((Control)label75).Location = location;
		((Control)Label59).Name = "Label59";
		Label label76 = Label59;
		size = new Size(17, 12);
		((Control)label76).Size = size;
		((Control)Label59).TabIndex = 3;
		Label59.Text = "32";
		Label42.AutoSize = true;
		Label label77 = Label42;
		location = new Point(151, 179);
		((Control)label77).Location = location;
		((Control)Label42).Name = "Label42";
		Label label78 = Label42;
		size = new Size(17, 12);
		((Control)label78).Size = size;
		((Control)Label42).TabIndex = 3;
		Label42.Text = "24";
		Label60.AutoSize = true;
		Label label79 = Label60;
		location = new Point(259, 179);
		((Control)label79).Location = location;
		((Control)Label60).Name = "Label60";
		Label label80 = Label60;
		size = new Size(17, 12);
		((Control)label80).Size = size;
		((Control)Label60).TabIndex = 3;
		Label60.Text = "54";
		Label35.AutoSize = true;
		Label label81 = Label35;
		location = new Point(97, 197);
		((Control)label81).Location = location;
		((Control)Label35).Name = "Label35";
		Label label82 = Label35;
		size = new Size(17, 12);
		((Control)label82).Size = size;
		((Control)Label35).TabIndex = 3;
		Label35.Text = "10";
		Label61.AutoSize = true;
		Label label83 = Label61;
		location = new Point(205, 197);
		((Control)label83).Location = location;
		((Control)Label61).Name = "Label61";
		Label label84 = Label61;
		size = new Size(17, 12);
		((Control)label84).Size = size;
		((Control)Label61).TabIndex = 3;
		Label61.Text = "40";
		Label43.AutoSize = true;
		Label label85 = Label43;
		location = new Point(151, 53);
		((Control)label85).Location = location;
		((Control)Label43).Name = "Label43";
		Label label86 = Label43;
		size = new Size(17, 12);
		((Control)label86).Size = size;
		((Control)Label43).TabIndex = 3;
		Label43.Text = "17";
		Label62.AutoSize = true;
		Label label87 = Label62;
		location = new Point(259, 53);
		((Control)label87).Location = location;
		((Control)Label62).Name = "Label62";
		Label label88 = Label62;
		size = new Size(17, 12);
		((Control)label88).Size = size;
		((Control)Label62).TabIndex = 3;
		Label62.Text = "47";
		Label30.AutoSize = true;
		Label label89 = Label30;
		location = new Point(97, 107);
		((Control)label89).Location = location;
		((Control)Label30).Name = "Label30";
		Label label90 = Label30;
		size = new Size(17, 12);
		((Control)label90).Size = size;
		((Control)Label30).TabIndex = 3;
		Label30.Text = "05";
		Label63.AutoSize = true;
		Label label91 = Label63;
		location = new Point(205, 107);
		((Control)label91).Location = location;
		((Control)Label63).Name = "Label63";
		Label label92 = Label63;
		size = new Size(17, 12);
		((Control)label92).Size = size;
		((Control)Label63).TabIndex = 3;
		Label63.Text = "35";
		Label44.AutoSize = true;
		Label label93 = Label44;
		location = new Point(151, 197);
		((Control)label93).Location = location;
		((Control)Label44).Name = "Label44";
		Label label94 = Label44;
		size = new Size(17, 12);
		((Control)label94).Size = size;
		((Control)Label44).TabIndex = 3;
		Label44.Text = "25";
		Label64.AutoSize = true;
		Label label95 = Label64;
		location = new Point(259, 197);
		((Control)label95).Location = location;
		((Control)Label64).Name = "Label64";
		Label label96 = Label64;
		size = new Size(17, 12);
		((Control)label96).Size = size;
		((Control)Label64).TabIndex = 3;
		Label64.Text = "55";
		Label36.AutoSize = true;
		Label label97 = Label36;
		location = new Point(97, 251);
		((Control)label97).Location = location;
		((Control)Label36).Name = "Label36";
		Label label98 = Label36;
		size = new Size(17, 12);
		((Control)label98).Size = size;
		((Control)Label36).TabIndex = 3;
		Label36.Text = "13";
		Label65.AutoSize = true;
		Label label99 = Label65;
		location = new Point(205, 251);
		((Control)label99).Location = location;
		((Control)Label65).Name = "Label65";
		Label label100 = Label65;
		size = new Size(17, 12);
		((Control)label100).Size = size;
		((Control)Label65).TabIndex = 3;
		Label65.Text = "43";
		Label45.AutoSize = true;
		Label label101 = Label45;
		location = new Point(151, 107);
		((Control)label101).Location = location;
		((Control)Label45).Name = "Label45";
		Label label102 = Label45;
		size = new Size(17, 12);
		((Control)label102).Size = size;
		((Control)Label45).TabIndex = 3;
		Label45.Text = "20";
		Label66.AutoSize = true;
		Label label103 = Label66;
		location = new Point(259, 107);
		((Control)label103).Location = location;
		((Control)Label66).Name = "Label66";
		Label label104 = Label66;
		size = new Size(17, 12);
		((Control)label104).Size = size;
		((Control)Label66).TabIndex = 3;
		Label66.Text = "50";
		Label27.AutoSize = true;
		Label label105 = Label27;
		location = new Point(97, 73);
		((Control)label105).Location = location;
		((Control)Label27).Name = "Label27";
		Label label106 = Label27;
		size = new Size(17, 12);
		((Control)label106).Size = size;
		((Control)Label27).TabIndex = 3;
		Label27.Text = "03";
		Label67.AutoSize = true;
		Label label107 = Label67;
		location = new Point(205, 73);
		((Control)label107).Location = location;
		((Control)Label67).Name = "Label67";
		Label label108 = Label67;
		size = new Size(17, 12);
		((Control)label108).Size = size;
		((Control)Label67).TabIndex = 3;
		Label67.Text = "33";
		Label46.AutoSize = true;
		Label label109 = Label46;
		location = new Point(151, 251);
		((Control)label109).Location = location;
		((Control)Label46).Name = "Label46";
		Label label110 = Label46;
		size = new Size(17, 12);
		((Control)label110).Size = size;
		((Control)Label46).TabIndex = 3;
		Label46.Text = "28";
		Label68.AutoSize = true;
		Label label111 = Label68;
		location = new Point(259, 251);
		((Control)label111).Location = location;
		((Control)Label68).Name = "Label68";
		Label label112 = Label68;
		size = new Size(17, 12);
		((Control)label112).Size = size;
		((Control)Label68).TabIndex = 3;
		Label68.Text = "58";
		Label37.AutoSize = true;
		Label label113 = Label37;
		location = new Point(97, 215);
		((Control)label113).Location = location;
		((Control)Label37).Name = "Label37";
		Label label114 = Label37;
		size = new Size(17, 12);
		((Control)label114).Size = size;
		((Control)Label37).TabIndex = 3;
		Label37.Text = "11";
		Label69.AutoSize = true;
		Label label115 = Label69;
		location = new Point(205, 215);
		((Control)label115).Location = location;
		((Control)Label69).Name = "Label69";
		Label label116 = Label69;
		size = new Size(17, 12);
		((Control)label116).Size = size;
		((Control)Label69).TabIndex = 3;
		Label69.Text = "41";
		Label47.AutoSize = true;
		Label label117 = Label47;
		location = new Point(151, 71);
		((Control)label117).Location = location;
		((Control)Label47).Name = "Label47";
		Label label118 = Label47;
		size = new Size(17, 12);
		((Control)label118).Size = size;
		((Control)Label47).TabIndex = 3;
		Label47.Text = "18";
		Label70.AutoSize = true;
		Label label119 = Label70;
		location = new Point(259, 71);
		((Control)label119).Location = location;
		((Control)Label70).Name = "Label70";
		Label label120 = Label70;
		size = new Size(17, 12);
		((Control)label120).Size = size;
		((Control)Label70).TabIndex = 3;
		Label70.Text = "48";
		Label31.AutoSize = true;
		Label label121 = Label31;
		location = new Point(97, 125);
		((Control)label121).Location = location;
		((Control)Label31).Name = "Label31";
		Label label122 = Label31;
		size = new Size(17, 12);
		((Control)label122).Size = size;
		((Control)Label31).TabIndex = 3;
		Label31.Text = "06";
		Label71.AutoSize = true;
		Label label123 = Label71;
		location = new Point(205, 125);
		((Control)label123).Location = location;
		((Control)Label71).Name = "Label71";
		Label label124 = Label71;
		size = new Size(17, 12);
		((Control)label124).Size = size;
		((Control)Label71).TabIndex = 3;
		Label71.Text = "36";
		Label48.AutoSize = true;
		Label label125 = Label48;
		location = new Point(151, 215);
		((Control)label125).Location = location;
		((Control)Label48).Name = "Label48";
		Label label126 = Label48;
		size = new Size(17, 12);
		((Control)label126).Size = size;
		((Control)Label48).TabIndex = 3;
		Label48.Text = "26";
		Label72.AutoSize = true;
		Label label127 = Label72;
		location = new Point(259, 215);
		((Control)label127).Location = location;
		((Control)Label72).Name = "Label72";
		Label label128 = Label72;
		size = new Size(17, 12);
		((Control)label128).Size = size;
		((Control)Label72).TabIndex = 3;
		Label72.Text = "56";
		Label38.AutoSize = true;
		Label label129 = Label38;
		location = new Point(97, 269);
		((Control)label129).Location = location;
		((Control)Label38).Name = "Label38";
		Label label130 = Label38;
		size = new Size(17, 12);
		((Control)label130).Size = size;
		((Control)Label38).TabIndex = 3;
		Label38.Text = "14";
		Label73.AutoSize = true;
		Label label131 = Label73;
		location = new Point(205, 269);
		((Control)label131).Location = location;
		((Control)Label73).Name = "Label73";
		Label label132 = Label73;
		size = new Size(17, 12);
		((Control)label132).Size = size;
		((Control)Label73).TabIndex = 3;
		Label73.Text = "44";
		Label49.AutoSize = true;
		Label label133 = Label49;
		location = new Point(151, 125);
		((Control)label133).Location = location;
		((Control)Label49).Name = "Label49";
		Label label134 = Label49;
		size = new Size(17, 12);
		((Control)label134).Size = size;
		((Control)Label49).TabIndex = 3;
		Label49.Text = "21";
		Label74.AutoSize = true;
		Label label135 = Label74;
		location = new Point(259, 125);
		((Control)label135).Location = location;
		((Control)Label74).Name = "Label74";
		Label label136 = Label74;
		size = new Size(17, 12);
		((Control)label136).Size = size;
		((Control)Label74).TabIndex = 3;
		Label74.Text = "51";
		Label50.AutoSize = true;
		Label label137 = Label50;
		location = new Point(151, 269);
		((Control)label137).Location = location;
		((Control)Label50).Name = "Label50";
		Label label138 = Label50;
		size = new Size(17, 12);
		((Control)label138).Size = size;
		((Control)Label50).TabIndex = 3;
		Label50.Text = "29";
		Label75.AutoSize = true;
		Label label139 = Label75;
		location = new Point(259, 269);
		((Control)label139).Location = location;
		((Control)Label75).Name = "Label75";
		Label label140 = Label75;
		size = new Size(17, 12);
		((Control)label140).Size = size;
		((Control)Label75).TabIndex = 3;
		Label75.Text = "59";
		Label85.AutoSize = true;
		Label label141 = Label85;
		location = new Point(259, 161);
		((Control)label141).Location = location;
		((Control)Label85).Name = "Label85";
		Label label142 = Label85;
		size = new Size(17, 12);
		((Control)label142).Size = size;
		((Control)Label85).TabIndex = 3;
		Label85.Text = "53";
		Label55.AutoSize = true;
		Label label143 = Label55;
		location = new Point(151, 161);
		((Control)label143).Location = location;
		((Control)Label55).Name = "Label55";
		Label label144 = Label55;
		size = new Size(17, 12);
		((Control)label144).Size = size;
		((Control)Label55).TabIndex = 3;
		Label55.Text = "23";
		Label32.AutoSize = true;
		Label label145 = Label32;
		location = new Point(97, 143);
		((Control)label145).Location = location;
		((Control)Label32).Name = "Label32";
		Label label146 = Label32;
		size = new Size(17, 12);
		((Control)label146).Size = size;
		((Control)Label32).TabIndex = 3;
		Label32.Text = "07";
		Label84.AutoSize = true;
		Label label147 = Label84;
		location = new Point(205, 161);
		((Control)label147).Location = location;
		((Control)Label84).Name = "Label84";
		Label label148 = Label84;
		size = new Size(17, 12);
		((Control)label148).Size = size;
		((Control)Label84).TabIndex = 3;
		Label84.Text = "38";
		Label76.AutoSize = true;
		Label label149 = Label76;
		location = new Point(205, 143);
		((Control)label149).Location = location;
		((Control)Label76).Name = "Label76";
		Label label150 = Label76;
		size = new Size(17, 12);
		((Control)label150).Size = size;
		((Control)Label76).TabIndex = 3;
		Label76.Text = "37";
		Label33.AutoSize = true;
		Label label151 = Label33;
		location = new Point(97, 161);
		((Control)label151).Location = location;
		((Control)Label33).Name = "Label33";
		Label label152 = Label33;
		size = new Size(17, 12);
		((Control)label152).Size = size;
		((Control)Label33).TabIndex = 3;
		Label33.Text = "08";
		Label51.AutoSize = true;
		Label label153 = Label51;
		location = new Point(151, 143);
		((Control)label153).Location = location;
		((Control)Label51).Name = "Label51";
		Label label154 = Label51;
		size = new Size(17, 12);
		((Control)label154).Size = size;
		((Control)Label51).TabIndex = 3;
		Label51.Text = "22";
		Label83.AutoSize = true;
		Label label155 = Label83;
		location = new Point(259, 233);
		((Control)label155).Location = location;
		((Control)Label83).Name = "Label83";
		Label label156 = Label83;
		size = new Size(17, 12);
		((Control)label156).Size = size;
		((Control)Label83).TabIndex = 3;
		Label83.Text = "57";
		Label77.AutoSize = true;
		Label label157 = Label77;
		location = new Point(259, 143);
		((Control)label157).Location = location;
		((Control)Label77).Name = "Label77";
		Label label158 = Label77;
		size = new Size(17, 12);
		((Control)label158).Size = size;
		((Control)Label77).TabIndex = 3;
		Label77.Text = "52";
		Label54.AutoSize = true;
		Label label159 = Label54;
		location = new Point(151, 233);
		((Control)label159).Location = location;
		((Control)Label54).Name = "Label54";
		Label label160 = Label54;
		size = new Size(17, 12);
		((Control)label160).Size = size;
		((Control)Label54).TabIndex = 3;
		Label54.Text = "27";
		Label39.AutoSize = true;
		Label label161 = Label39;
		location = new Point(97, 287);
		((Control)label161).Location = location;
		((Control)Label39).Name = "Label39";
		Label label162 = Label39;
		size = new Size(17, 12);
		((Control)label162).Size = size;
		((Control)Label39).TabIndex = 3;
		Label39.Text = "15";
		Label82.AutoSize = true;
		Label label163 = Label82;
		location = new Point(205, 233);
		((Control)label163).Location = location;
		((Control)Label82).Name = "Label82";
		Label label164 = Label82;
		size = new Size(17, 12);
		((Control)label164).Size = size;
		((Control)Label82).TabIndex = 3;
		Label82.Text = "42";
		Label78.AutoSize = true;
		Label label165 = Label78;
		location = new Point(205, 287);
		((Control)label165).Location = location;
		((Control)Label78).Name = "Label78";
		Label label166 = Label78;
		size = new Size(17, 12);
		((Control)label166).Size = size;
		((Control)Label78).TabIndex = 3;
		Label78.Text = "45";
		Label40.AutoSize = true;
		Label label167 = Label40;
		location = new Point(97, 233);
		((Control)label167).Location = location;
		((Control)Label40).Name = "Label40";
		Label label168 = Label40;
		size = new Size(17, 12);
		((Control)label168).Size = size;
		((Control)Label40).TabIndex = 3;
		Label40.Text = "12";
		Label52.AutoSize = true;
		Label label169 = Label52;
		location = new Point(151, 287);
		((Control)label169).Location = location;
		((Control)Label52).Name = "Label52";
		Label label170 = Label52;
		size = new Size(17, 12);
		((Control)label170).Size = size;
		((Control)Label52).TabIndex = 3;
		Label52.Text = "30";
		Label81.AutoSize = true;
		Label label171 = Label81;
		location = new Point(259, 89);
		((Control)label171).Location = location;
		((Control)Label81).Name = "Label81";
		Label label172 = Label81;
		size = new Size(17, 12);
		((Control)label172).Size = size;
		((Control)Label81).TabIndex = 3;
		Label81.Text = "49";
		Label79.AutoSize = true;
		Label label173 = Label79;
		location = new Point(259, 287);
		((Control)label173).Location = location;
		((Control)Label79).Name = "Label79";
		Label label174 = Label79;
		size = new Size(17, 12);
		((Control)label174).Size = size;
		((Control)Label79).TabIndex = 3;
		Label79.Text = "60";
		Label53.AutoSize = true;
		Label label175 = Label53;
		location = new Point(151, 89);
		((Control)label175).Location = location;
		((Control)Label53).Name = "Label53";
		Label label176 = Label53;
		size = new Size(17, 12);
		((Control)label176).Size = size;
		((Control)Label53).TabIndex = 3;
		Label53.Text = "19";
		Label80.AutoSize = true;
		Label label177 = Label80;
		location = new Point(205, 89);
		((Control)label177).Location = location;
		((Control)Label80).Name = "Label80";
		Label label178 = Label80;
		size = new Size(17, 12);
		((Control)label178).Size = size;
		((Control)Label80).TabIndex = 3;
		Label80.Text = "34";
		Label29.AutoSize = true;
		Label label179 = Label29;
		location = new Point(97, 89);
		((Control)label179).Location = location;
		((Control)Label29).Name = "Label29";
		Label label180 = Label29;
		size = new Size(17, 12);
		((Control)label180).Size = size;
		((Control)Label29).TabIndex = 3;
		Label29.Text = "04";
		((Control)GroupBox_現在曲順番).Controls.Add((Control)(object)ListView_現在BGM);
		((Control)GroupBox_現在曲順番).Enabled = false;
		GroupBox groupBox_現在曲順番 = GroupBox_現在曲順番;
		location = new Point(6, 108);
		((Control)groupBox_現在曲順番).Location = location;
		((Control)GroupBox_現在曲順番).Name = "GroupBox_現在曲順番";
		GroupBox groupBox_現在曲順番2 = GroupBox_現在曲順番;
		size = new Size(114, 338);
		((Control)groupBox_現在曲順番2).Size = size;
		((Control)GroupBox_現在曲順番).TabIndex = 7;
		GroupBox_現在曲順番.TabStop = false;
		GroupBox_現在曲順番.Text = "現在の曲順番";
		ListView_現在BGM.BackColor = Color.WhiteSmoke;
		ListView_現在BGM.FullRowSelect = true;
		ListView listView_現在BGM = ListView_現在BGM;
		location = new Point(6, 31);
		((Control)listView_現在BGM).Location = location;
		((Control)ListView_現在BGM).Name = "ListView_現在BGM";
		ListView listView_現在BGM2 = ListView_現在BGM;
		size = new Size(99, 301);
		((Control)listView_現在BGM2).Size = size;
		((Control)ListView_現在BGM).TabIndex = 0;
		ListView_現在BGM.UseCompatibleStateImageBehavior = false;
		((Control)GroupBox_HES読込).Controls.Add((Control)(object)Button1);
		((Control)GroupBox_HES読込).Controls.Add((Control)(object)TextBox_BGM_ファイル名);
		((Control)GroupBox_HES読込).Controls.Add((Control)(object)Label86);
		GroupBox groupBox_HES読込 = GroupBox_HES読込;
		location = new Point(126, 6);
		((Control)groupBox_HES読込).Location = location;
		((Control)GroupBox_HES読込).Name = "GroupBox_HES読込";
		GroupBox groupBox_HES読込2 = GroupBox_HES読込;
		size = new Size(313, 46);
		((Control)groupBox_HES読込2).Size = size;
		((Control)GroupBox_HES読込).TabIndex = 6;
		GroupBox_HES読込.TabStop = false;
		GroupBox_HES読込.Text = "GBSファイル読込";
		Button button = Button1;
		location = new Point(267, 16);
		((Control)button).Location = location;
		((Control)Button1).Name = "Button1";
		Button button2 = Button1;
		size = new Size(40, 23);
		((Control)button2).Size = size;
		((Control)Button1).TabIndex = 2;
		((ButtonBase)Button1).Text = "参照";
		((ButtonBase)Button1).UseVisualStyleBackColor = true;
		((Control)TextBox_BGM_ファイル名).AllowDrop = true;
		((TextBoxBase)TextBox_BGM_ファイル名).BackColor = SystemColors.Window;
		TextBox textBox_BGM_ファイル名 = TextBox_BGM_ファイル名;
		location = new Point(63, 18);
		((Control)textBox_BGM_ファイル名).Location = location;
		((Control)TextBox_BGM_ファイル名).Name = "TextBox_BGM_ファイル名";
		((TextBoxBase)TextBox_BGM_ファイル名).ReadOnly = true;
		TextBox textBox_BGM_ファイル名2 = TextBox_BGM_ファイル名;
		size = new Size(198, 19);
		((Control)textBox_BGM_ファイル名2).Size = size;
		((Control)TextBox_BGM_ファイル名).TabIndex = 1;
		Label86.AutoSize = true;
		Label label181 = Label86;
		location = new Point(6, 21);
		((Control)label181).Location = location;
		((Control)Label86).Name = "Label86";
		Label label182 = Label86;
		size = new Size(51, 12);
		((Control)label182).Size = size;
		((Control)Label86).TabIndex = 0;
		Label86.Text = "ファイル名";
		SizeF autoScaleDimensions = new SizeF(6f, 12f);
		((ContainerControl)this).AutoScaleDimensions = autoScaleDimensions;
		((ContainerControl)this).AutoScaleMode = (AutoScaleMode)1;
		size = new Size(476, 506);
		((Form)this).ClientSize = size;
		((Control)this).Controls.Add((Control)(object)TabControl1);
		((Form)this).FormBorderStyle = (FormBorderStyle)1;
		((Form)this).Icon = (Icon)componentResourceManager.GetObject("$this.Icon");
		((Form)this).MaximizeBox = false;
		((Control)this).Name = "Form1";
		((Form)this).Text = "GBgbs V1.0";
		((Control)TabControl1).ResumeLayout(false);
		((Control)TabPage1).ResumeLayout(false);
		((Control)TabPage1).PerformLayout();
		((Control)GroupBox_保存名設定).ResumeLayout(false);
		((Control)GroupBox_保存名設定).PerformLayout();
		((Control)GroupBox_タイトル選択).ResumeLayout(false);
		((Control)GroupBox_GB読込).ResumeLayout(false);
		((Control)GroupBox_GB読込).PerformLayout();
		((Control)GroupBox_GBS作成情報).ResumeLayout(false);
		((Control)GroupBox_GBS作成情報).PerformLayout();
		((Control)GroupBox_効果音設定).ResumeLayout(false);
		((Control)GroupBox_効果音設定).PerformLayout();
		((Control)GroupBox1).ResumeLayout(false);
		((Control)GroupBox1).PerformLayout();
		((Control)GroupBox3).ResumeLayout(false);
		((Control)GroupBox3).PerformLayout();
		((Control)TabPage2).ResumeLayout(false);
		((Control)GroupBox7).ResumeLayout(false);
		((Control)GroupBox7).PerformLayout();
		((Control)GroupBox_hes情報).ResumeLayout(false);
		((Control)GroupBox_hes情報).PerformLayout();
		((Control)GroupBox_曲順編集).ResumeLayout(false);
		((Control)GroupBox_曲順編集).PerformLayout();
		((Control)GroupBox_現在曲順番).ResumeLayout(false);
		((Control)GroupBox_HES読込).ResumeLayout(false);
		((Control)GroupBox_HES読込).PerformLayout();
		((Control)this).ResumeLayout(false);
	}

	private void Form1_Load(object sender, EventArgs e)
	{
		//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_014f: Unknown result type (might be due to invalid IL or missing references)
		TextBox_ファイル名.Text = "( ここにファイルをドラッグ＆ドロップ or 参照で開く )";
		TextBox_コメント.Text = "作成元のGB/GBC-ROMファイルを読み込んでください。";
		ListView_現在BGM.View = (View)1;
		ListView_可能BGM.View = (View)1;
		ListView_現在BGM.Columns.Add("Tr", 30, (HorizontalAlignment)0);
		ListView_現在BGM.Columns.Add("BGM", 48, (HorizontalAlignment)0);
		ListView_可能BGM.Columns.Add("BGM", 48, (HorizontalAlignment)0);
		if (!File.Exists(Application.StartupPath + "\\GBSDAT\\GBGBS.DAT"))
		{
			Interaction.MsgBox((object)"「GBSDAT」フォルダ、またはGBSDATフォルダ内に「GBGBS.DAT」ファイルがありません。\r\nGBgbs.exeと同じ場所にGBSDATフォルダを置いて下さい。[ERR1]", (MsgBoxStyle)16, (object)"データファイルがありません");
			((TextBoxBase)TextBox_コメント).ForeColor = Color.Red;
			TextBox_コメント.Text = "終了させてからGBgbs.exeと同じ場所にGBSDATフォルダを置いて下さい。[ERR1]";
			((Control)GroupBox_GB読込).Enabled = false;
			((Control)GroupBox_HES読込).Enabled = false;
			return;
		}
		StreamReader streamReader = new StreamReader(Application.StartupPath + "\\GBSDAT\\GBGBS.DAT", Encoding.GetEncoding("Shift-JIS"));
		string text = streamReader.ReadLine();
		string[] array = text.Split(new char[1] { ',' });
		string text2 = array[0];
		text2 = text2.Substring(0, 4);
		if (Operators.CompareString(text2, "V1.0", false) != 0)
		{
			Interaction.MsgBox((object)"「GBGBS.dat」ファイルのバージョンが違うためGBSを作成することができません。\r\nGBSDATフォルダにGBgbs V1.0用の「GBGBS.dat」ファイルを入れてください。[ERR2]", (MsgBoxStyle)16, (object)"DATファイルバージョン違い");
			streamReader.Close();
			((TextBoxBase)TextBox_コメント).ForeColor = Color.Red;
			TextBox_コメント.Text = "終了させてからGBSDATフォルダにGBgbs V1.0用の「GBGBS.dat」ファイルを入れてください。[ERR2]";
			((Control)GroupBox_GB読込).Enabled = false;
			((Control)GroupBox_HES読込).Enabled = false;
			return;
		}
		streamReader.Close();
		ComboBox_タイトル選択.Items.Clear();
		StreamReader streamReader2 = new StreamReader(Application.StartupPath + "\\GBSDAT\\GBGBS.DAT", Encoding.GetEncoding("Shift-JIS"));
		string text3 = streamReader2.ReadLine();
		タイトル数 = 0;
		checked
		{
			while (!Information.IsNothing((object)text3))
			{
				string[] array2 = text3.Split(new char[1] { ',' });
				string text4 = array2[5];
				string text5 = array2[7];
				string text6 = text4 + " (" + text5 + ")";
				ComboBox_タイトル選択.Items.Add((object)text6);
				タイトル数++;
				text3 = streamReader2.ReadLine();
			}
			ComboBox_タイトル選択.SelectedIndex = 0;
			streamReader2.Close();
		}
	}

	private void Button2_Click(object sender, EventArgs e)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Invalid comparison between Unknown and I4
		//IL_012a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00eb: Unknown result type (might be due to invalid IL or missing references)
		try
		{
			OpenFileDialog val = new OpenFileDialog();
			((FileDialog)val).FileName = "";
			((FileDialog)val).InitialDirectory = "";
			((FileDialog)val).Filter = "GBファイル(*.gb/*.gbc)|*.gb;*gbc";
			((FileDialog)val).FilterIndex = 1;
			((FileDialog)val).Title = "GBファイルを選択してください";
			((FileDialog)val).RestoreDirectory = true;
			val.CheckFileExists = true;
			((FileDialog)val).CheckPathExists = true;
			if ((int)((CommonDialog)val).ShowDialog() == 1)
			{
				FileStream fileStream = new FileStream(((FileDialog)val).FileName, FileMode.Open, FileAccess.Read);
				ArDataGB = new byte[checked((int)(fileStream.Length - 1) + 1)];
				BinaryReader binaryReader = new BinaryReader(fileStream);
				binaryReader.Read(ArDataGB, 0, ArDataGB.Length);
				binaryReader.Close();
				fileStream.Close();
				if (ArDataGB.Length < 8192)
				{
					Interaction.MsgBox((object)"8KByte以下のGB/GBC-ROMファイルは対応していません。[ERR:10]", (MsgBoxStyle)48, (object)"ファイルエラー");
					return;
				}
				if (ArDataGB.Length % 8192 != 0)
				{
					Interaction.MsgBox((object)"ファイルサイズが異常です。[ERR:12]", (MsgBoxStyle)48, (object)"ファイルエラー");
					return;
				}
				TextBox_ファイル名.Text = Path.GetFileName(((FileDialog)val).FileName);
				GBCRC();
				GBデータベース検索();
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			Interaction.MsgBox((object)"エラーが発生したため現在の作業を中止します。[ERR13]", (MsgBoxStyle)16, (object)"エラー");
			クリア();
			((Control)GroupBox_GBS作成情報).Enabled = false;
			((Control)GroupBox_保存名設定).Enabled = false;
			((Control)Button_GBS保存).Enabled = false;
			ProjectData.ClearProjectError();
		}
	}

	private void TextBox_ファイル名_DragDrop(object sender, DragEventArgs e)
	{
		//IL_014d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0113: Unknown result type (might be due to invalid IL or missing references)
		try
		{
			string path = Conversions.ToString(NewLateBinding.LateIndexGet(e.Data.GetData(DataFormats.FileDrop), new object[1] { 0 }, (string[])null));
			if (Operators.CompareString(Path.GetExtension(path), ".GB", false) == 0 || Operators.CompareString(Path.GetExtension(path), ".gb", false) == 0 || Operators.CompareString(Path.GetExtension(path), ".GBC", false) == 0 || Operators.CompareString(Path.GetExtension(path), ".gbc", false) == 0)
			{
				FileStream fileStream = new FileStream(path, FileMode.Open, FileAccess.Read);
				ArDataGB = new byte[checked((int)(fileStream.Length - 1) + 1)];
				BinaryReader binaryReader = new BinaryReader(fileStream);
				binaryReader.Read(ArDataGB, 0, ArDataGB.Length);
				binaryReader.Close();
				fileStream.Close();
				if (ArDataGB.Length < 8192)
				{
					Interaction.MsgBox((object)"8KByte以下のGB/GBC-ROMファイルは対応していません。[ERR:20]", (MsgBoxStyle)48, (object)"ファイルエラー");
					return;
				}
				if (ArDataGB.Length % 8192 != 0)
				{
					Interaction.MsgBox((object)"ファイルサイズが異常です。[ERR:22]", (MsgBoxStyle)48, (object)"ファイルエラー");
					return;
				}
				TextBox_ファイル名.Text = Path.GetFileName(path);
				GBCRC();
				GBデータベース検索();
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			Interaction.MsgBox((object)"エラーが発生したため現在の作業を中止します。[ERR23]", (MsgBoxStyle)16, (object)"エラー");
			クリア();
			((Control)GroupBox_GBS作成情報).Enabled = false;
			((Control)GroupBox_保存名設定).Enabled = false;
			((Control)Button_GBS保存).Enabled = false;
			ProjectData.ClearProjectError();
		}
	}

	private void TextBox_ファイル名_DragEnter(object sender, DragEventArgs e)
	{
		if (e.Data.GetDataPresent(DataFormats.FileDrop))
		{
			e.Effect = (DragDropEffects)1;
		}
	}

	private void Button3_Click(object sender, EventArgs e)
	{
		//IL_07ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		//IL_0078: Invalid comparison between Unknown and I4
		//IL_0683: Unknown result type (might be due to invalid IL or missing references)
		//IL_07be: Unknown result type (might be due to invalid IL or missing references)
		try
		{
			if (RadioButton_ファイル名同.Checked)
			{
				((FileDialog)SaveFileDialog1).FileName = Path.GetFileNameWithoutExtension(TextBox_ファイル名.Text);
			}
			else
			{
				((FileDialog)SaveFileDialog1).FileName = TextBox_ROM情報_タイトル.Text;
			}
			((FileDialog)SaveFileDialog1).Title = "保存するファイル名を入力して下さい。";
			((FileDialog)SaveFileDialog1).AddExtension = true;
			((FileDialog)SaveFileDialog1).Filter = "GBSファイル(*.gbs)|*.gbs";
			if ((int)((CommonDialog)SaveFileDialog1).ShowDialog() != 1)
			{
				return;
			}
			checked
			{
				ArDataGBS = new byte[GB_サイズ - 1 + 1];
				ArDataGBS[0] = 71;
				ArDataGBS[1] = 66;
				ArDataGBS[2] = 83;
				ArDataGBS[3] = (byte)H3_バージョン;
				if (RB_効果音削除する.Checked)
				{
					ArDataGBS[4] = (byte)ＢＧＭ数;
				}
				else
				{
					ArDataGBS[4] = (byte)H4_曲数;
				}
				ArDataGBS[5] = (byte)H5_開始曲No;
				ArDataGBS[6] = (byte)H6_LOAD_アド1;
				ArDataGBS[7] = (byte)H7_LOAD_アド2;
				ArDataGBS[8] = (byte)H8_INIT_アド1;
				ArDataGBS[9] = (byte)H9_INIT_アド2;
				ArDataGBS[10] = (byte)HA_プレイアド1;
				ArDataGBS[11] = (byte)HB_プレイアド2;
				ArDataGBS[12] = (byte)HC_スタックアド1;
				ArDataGBS[13] = (byte)HD_スタックアド2;
				ArDataGBS[14] = (byte)HE_ＴＭＡ;
				ArDataGBS[15] = (byte)HF_ＴＭＣ;
				ArDataGBS_songname = new byte[65];
				ArDataGBS_songname = Encoding.GetEncoding(932).GetBytes(TextBox_GBS_タイトル.Text);
				if (ArDataGBS_songname.Length > 32)
				{
					int num = 0;
					do
					{
						ArDataGBS[16 + num] = ArDataGBS_songname[num];
						num++;
					}
					while (num <= 31);
				}
				else
				{
					int num2 = ArDataGBS_songname.Length - 1;
					for (int num = 0; num <= num2; num++)
					{
						ArDataGBS[16 + num] = ArDataGBS_songname[num];
					}
				}
				ArDataGBS_aerthisut = new byte[65];
				ArDataGBS_aerthisut = Encoding.GetEncoding(932).GetBytes(TextBox_GBS_アーティスト.Text);
				if (ArDataGBS_aerthisut.Length > 32)
				{
					int num = 0;
					do
					{
						ArDataGBS[48 + num] = ArDataGBS_aerthisut[num];
						num++;
					}
					while (num <= 31);
				}
				else
				{
					int num3 = ArDataGBS_aerthisut.Length - 1;
					for (int num = 0; num <= num3; num++)
					{
						ArDataGBS[48 + num] = ArDataGBS_aerthisut[num];
					}
				}
				ArDataGBS_copyright = new byte[65];
				ArDataGBS_copyright = Encoding.GetEncoding(932).GetBytes(TextBox_GBS_コピーライト.Text);
				if (ArDataGBS_copyright.Length > 32)
				{
					int num = 0;
					do
					{
						ArDataGBS[80 + num] = ArDataGBS_copyright[num];
						num++;
					}
					while (num <= 31);
				}
				else
				{
					int num4 = ArDataGBS_copyright.Length - 1;
					for (int num = 0; num <= num4; num++)
					{
						ArDataGBS[80 + num] = ArDataGBS_copyright[num];
					}
				}
				int num5 = H7_LOAD_アド2 * 256 + H6_LOAD_アド1;
				int num6 = H9_INIT_アド2 * 256 + H8_INIT_アド1;
				int num7 = num6 - num5 + 96;
				ArDataGBS[num7] = 73;
				ArDataGBS[num7 + 1] = 78;
				ArDataGBS[num7 + 2] = 73;
				ArDataGBS[num7 + 3] = 84;
				ArDataGBS[num7 + 4] = 68;
				ArDataGBS[num7 + 5] = 65;
				ArDataGBS[num7 + 6] = 84;
				ArDataGBS[num7 + 7] = 65;
				ArDataGBS[num7 + 8] = 71;
				ArDataGBS[num7 + 9] = 66;
				if (ナンバー >= 256)
				{
					ArDataGBS[num7 + 10] = (byte)unchecked(ナンバー % 256);
					ArDataGBS[num7 + 11] = (byte)unchecked(ナンバー / 256);
				}
				else
				{
					ArDataGBS[num7 + 10] = (byte)ナンバー;
					ArDataGBS[num7 + 11] = 0;
				}
				if (ソングテーブルの有無)
				{
					if (ソングテーブル_開始アド >= 256)
					{
						ArDataGBS[num7 + 12] = (byte)unchecked(ソングテーブル_開始アド % 256);
						ArDataGBS[num7 + 13] = (byte)unchecked(ソングテーブル_開始アド / 256);
					}
					else
					{
						ArDataGBS[num7 + 12] = (byte)ソングテーブル_開始アド;
						ArDataGBS[num7 + 13] = 0;
					}
				}
				else
				{
					ArDataGBS[num7 + 12] = 0;
					ArDataGBS[num7 + 13] = 0;
				}
				ArDataGBS[num7 + 14] = (byte)ＢＧＭ数;
				ArDataGBS[num7 + 15] = (byte)効果音数;
				int num8 = unchecked(Init_文字数 / 3) - 1;
				for (int num = 0; num <= num8; num++)
				{
					ArDataGBS[Init_開始アド + num] = Init_データ[num];
				}
				if (Otherの有無)
				{
					int num9 = unchecked(Other_文字数 / 3) - 1;
					for (int num = 0; num <= num9; num++)
					{
						ArDataGBS[Other_開始アド + num] = Other_データ[num];
					}
				}
				if (ソングテーブルの有無)
				{
					int num10 = unchecked(ソングテーブル_文字数 / 3) - 1;
					for (int num = 0; num <= num10; num++)
					{
						ArDataGBS[ソングテーブル_開始アド + num] = ソングテーブル_データ[num];
					}
				}
				int num11 = コピーアド範囲.Length + 1;
				int[] array = new int[unchecked(num11 / 28) * 4 - 1 + 1];
				int num12 = 0;
				int num13 = unchecked(num11 / 28) * 4 - 1;
				for (int num = 0; num <= num13; num++)
				{
					string value = コピーアド範囲.Substring(num12, 6);
					int num14 = Convert.ToInt32(value, 16);
					array[num] = num14;
					num12 += 7;
				}
				num12 = 0;
				int num15 = unchecked(num11 / 28) * 2 - 1;
				for (int num = 0; num <= num15; num++)
				{
					if (array[num12] > ArDataGB.Length)
					{
						Interaction.MsgBox((object)("タイトル選択の間違えの可能性があります。以下の原因でGBSを作成することはできません。[ERR30]\r\n\r\n詳細：切り取り範囲のサイズオーバー\r\n原因：ROMサイズ「 " + Conversion.Hex(ArDataGB.Length) + "h 」に対して「 " + Conversion.Hex(array[num12]) + "h 」を切り取り"), (MsgBoxStyle)48, (object)"オーバー");
						クリア();
						((Control)GroupBox_GBS作成情報).Enabled = false;
						((Control)Button_GBS保存).Enabled = false;
						((Control)GroupBox_保存名設定).Enabled = false;
						return;
					}
					num12 += 2;
				}
				num12 = 0;
				int num16 = unchecked(num11 / 28) - 1;
				for (int num = 0; num <= num16; num++)
				{
					int num17 = 0;
					int num18 = array[num12];
					int num19 = array[num12 + 2];
					for (int i = num18; i <= num19; i++)
					{
						ArDataGBS[array[num12 + 1] + num17] = ArDataGB[i];
						num17++;
					}
					num12 += 4;
				}
				if (バイト変更の有無)
				{
					int num20 = unchecked(バイト変更_文字数 / 10) - 1;
					for (int num = 0; num <= num20; num++)
					{
						ArDataGBS[バイト変更_アド[num]] = バイト変更_データ[num];
					}
				}
				string fileName = ((FileDialog)SaveFileDialog1).FileName;
				FileStream fileStream = new FileStream(fileName, FileMode.Create, FileAccess.Write);
				fileStream.Write(ArDataGBS, 0, ArDataGBS.Length);
				fileStream.Close();
				Interaction.MsgBox((object)("出力先：" + ((FileDialog)SaveFileDialog1).FileName + "\r\n\r\nGBSファイルを作成しました。"), (MsgBoxStyle)64, (object)"作成完了");
				TextBox_コメント.Text = "作成元のGB/GBC-ROMファイルを読み込んでください。";
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			Interaction.MsgBox((object)"エラーが発生したため現在の作業を中止します。[ERR31]", (MsgBoxStyle)16, (object)"エラー");
			クリア();
			((Control)GroupBox_GBS作成情報).Enabled = false;
			((Control)GroupBox_保存名設定).Enabled = false;
			((Control)Button_GBS保存).Enabled = false;
			ProjectData.ClearProjectError();
		}
	}

	public void GBCRC()
	{
		if (CRC32Table[1] == 0)
		{
			SetCRC32Table();
		}
		int num = Information.UBound((Array)ArDataGB, 1);
		int num2 = -1;
		int num3 = num;
		for (int i = 0; i <= num3; i = checked(i + 1))
		{
			int num4 = ArDataGB[i] ^ (num2 & 0xFF);
			num2 = (((num2 & -256) / 256) & 0xFFFFFF) ^ CRC32Table[num4];
		}
		num2 ^= -1;
		string text = Conversion.Hex(num2);
		if (Strings.Len(text) < 8)
		{
			text = new string('0', checked(8 - Strings.Len(text))) + text;
		}
		if (num == 0)
		{
			STcrc = "00000000";
		}
		else
		{
			STcrc = text;
		}
	}

	public void GBデータベース検索()
	{
		StreamReader streamReader = new StreamReader(Application.StartupPath + "\\GBSDAT\\GBGBS.DAT", Encoding.GetEncoding("Shift-JIS"));
		string text = streamReader.ReadLine();
		checked
		{
			while (!Information.IsNothing((object)text))
			{
				string[] array = text.Split(new char[1] { ',' });
				string text2 = array[0];
				string text3 = array[1];
				string text4 = array[2];
				string text5 = array[3];
				string text6 = array[4];
				string text7 = array[5];
				string text8 = array[6];
				string text9 = array[7];
				string text10 = array[8];
				string text11 = array[9];
				string text12 = array[10];
				string text13 = array[11];
				string text14 = array[12];
				string text15 = array[13];
				string text16 = array[14];
				string text17 = array[15];
				string text18 = array[16];
				string text19 = array[17];
				string text20 = array[18];
				string value = array[19];
				string text21 = array[20];
				string text22 = array[21];
				string text23 = array[22];
				string text24 = array[23];
				string text25 = array[24];
				string text26 = array[25];
				string text27 = array[26];
				string text28 = array[27];
				if (Operators.CompareString(STcrc, text3, false) == 0 || Operators.CompareString(STcrc, text4, false) == 0 || Operators.CompareString(STcrc, text5, false) == 0 || Operators.CompareString(STcrc, text6, false) == 0)
				{
					タイトル表示 = false;
					ComboBox_タイトル選択.SelectedIndex = Conversions.ToInteger(text2);
					if (Operators.CompareString(text10, "", false) == 0)
					{
						((TextBoxBase)TextBox_コメント).ForeColor = Color.Red;
						TextBox_コメント.Text = "GBS作成テンプレートが未登録のため対応していません。[ERR:40]";
						クリア();
						((Control)GroupBox_タイトル選択).Enabled = true;
						GroupBox_タイトル選択.Text = "タイトル選択 [自動選択済み](選択することはできません)";
						((Control)ComboBox_タイトル選択).Enabled = false;
						((Control)GroupBox_GBS作成情報).Enabled = false;
						((Control)Button_GBS保存).Enabled = false;
						((Control)GroupBox_保存名設定).Enabled = false;
						streamReader.Close();
						return;
					}
					TextBox_GBS_タイトル.Text = text7;
					TextBox_GBS_アーティスト.Text = "<?>";
					TextBox_GBS_コピーライト.Text = text8 + " " + text9;
					ナンバー = Convert.ToInt32(text2);
					TextBox_ROM情報_タイトル.Text = text7;
					ＢＧＭ数 = Convert.ToInt32(text10, 16);
					TextBox_BGM数.Text = "1-" + Conversions.ToString(ＢＧＭ数) + " [" + Conversions.ToString(ＢＧＭ数) + "曲]";
					効果音数 = Convert.ToInt32(text11, 16);
					if (Operators.CompareString(text11, "0", false) == 0)
					{
						TextBox_効果音数.Text = "なし [0曲]";
					}
					else
					{
						TextBox_効果音数.Text = Conversions.ToString(ＢＧＭ数 + 1) + "-" + Conversions.ToString(ＢＧＭ数 + 効果音数) + " [" + Conversions.ToString(効果音数) + "曲]";
					}
					GB_サイズ = Convert.ToInt32(text26, 16);
					TextBox_GBSサイズ.Text = text26.PadLeft(4, '0');
					H3_バージョン = Convert.ToInt32(text12, 16);
					TextBox_VER.Text = text12.PadLeft(2, '0');
					H4_曲数 = Convert.ToInt32(text13, 16);
					TextBox_曲数.Text = text13.PadLeft(2, '0');
					H5_開始曲No = Convert.ToInt32(text14, 16);
					TextBox_開始曲.Text = text14.PadLeft(2, '0');
					H6_LOAD_アド1 = Convert.ToInt32(text15.Substring(2, 2), 16);
					H7_LOAD_アド2 = Convert.ToInt32(text15.Substring(0, 2), 16);
					TextBox_load.Text = text15.PadLeft(4, '0');
					H8_INIT_アド1 = Convert.ToInt32(text16.Substring(2, 2), 16);
					H9_INIT_アド2 = Convert.ToInt32(text16.Substring(0, 2), 16);
					TextBox_init.Text = text16.PadLeft(4, '0');
					HA_プレイアド1 = Convert.ToInt32(text17.Substring(2, 2), 16);
					HB_プレイアド2 = Convert.ToInt32(text17.Substring(0, 2), 16);
					TextBox_play.Text = text17.PadLeft(4, '0');
					HC_スタックアド1 = Convert.ToInt32(text18.Substring(2, 2), 16);
					HD_スタックアド2 = Convert.ToInt32(text18.Substring(0, 2), 16);
					TextBox_stak.Text = text18.PadLeft(4, '0');
					HE_ＴＭＡ = Convert.ToInt32(text19, 16);
					TextBox_TMA.Text = text19.PadLeft(2, '0');
					HF_ＴＭＣ = Convert.ToInt32(text20, 16);
					TextBox_TMC.Text = text20.PadLeft(2, '0');
					Init_開始アド = Convert.ToInt32(value, 16);
					Init_文字数 = text21.Length + 1;
					Init_データ = new byte[unchecked(Init_文字数 / 3) - 1 + 1];
					int num = 0;
					int num2 = unchecked(Init_文字数 / 3) - 1;
					for (int i = 0; i <= num2; i++)
					{
						string value2 = text21.Substring(num, 2);
						string text29 = Conversions.ToString(Convert.ToInt32(value2, 16));
						Init_データ[i] = Conversions.ToByte(text29);
						num += 3;
					}
					if (Operators.CompareString(text22, "", false) == 0)
					{
						Otherの有無 = false;
					}
					else
					{
						Otherの有無 = true;
						Other_開始アド = Convert.ToInt32(text22, 16);
						Other_文字数 = text23.Length + 1;
						Other_データ = new byte[unchecked(Other_文字数 / 3) - 1 + 1];
						num = 0;
						int num3 = unchecked(Other_文字数 / 3) - 1;
						for (int i = 0; i <= num3; i++)
						{
							string value3 = text23.Substring(num, 2);
							string text30 = Conversions.ToString(Convert.ToInt32(value3, 16));
							Other_データ[i] = Conversions.ToByte(text30);
							num += 3;
						}
					}
					if (Operators.CompareString(text24, "", false) == 0)
					{
						ソングテーブルの有無 = false;
					}
					else
					{
						ソングテーブルの有無 = true;
						ソングテーブル_開始アド = Convert.ToInt32(text24, 16);
						ソングテーブル_文字数 = text25.Length + 1;
						ソングテーブル_データ = new byte[unchecked(ソングテーブル_文字数 / 3) - 1 + 1];
						num = 0;
						int num4 = unchecked(ソングテーブル_文字数 / 3) - 1;
						for (int i = 0; i <= num4; i++)
						{
							string value4 = text25.Substring(num, 2);
							string text31 = Conversions.ToString(Convert.ToInt32(value4, 16));
							ソングテーブル_データ[i] = Conversions.ToByte(text31);
							num += 3;
						}
					}
					if (Operators.CompareString(text28, "", false) == 0)
					{
						バイト変更の有無 = false;
					}
					else
					{
						バイト変更の有無 = true;
						バイト変更_文字数 = text28.Length + 1;
						バイト変更_アド = new int[unchecked(バイト変更_文字数 / 10) - 1 + 1];
						バイト変更_データ = new byte[unchecked(バイト変更_文字数 / 10) - 1 + 1];
						num = 0;
						int num5 = unchecked(バイト変更_文字数 / 10) - 1;
						for (int i = 0; i <= num5; i++)
						{
							string value5 = text28.Substring(num, 6);
							バイト変更_アド[i] = Convert.ToInt32(value5, 16);
							num += 10;
						}
						num = 0;
						int num6 = unchecked(バイト変更_文字数 / 10) - 1;
						for (int i = 0; i <= num6; i++)
						{
							string value5 = text28.Substring(num + 7, 2);
							バイト変更_データ[i] = (byte)Convert.ToInt32(value5, 16);
							num += 10;
						}
					}
					コピーアド範囲 = text27;
					((TextBoxBase)TextBox_コメント).ForeColor = Color.Black;
					TextBox_コメント.Text = "「GBSファイル保存」をクリックして下さい。";
					((Control)GroupBox_タイトル選択).Enabled = true;
					GroupBox_タイトル選択.Text = "タイトル選択 [自動選択済み](選択することはできません)";
					((Control)ComboBox_タイトル選択).Enabled = false;
					((Control)GroupBox_GBS作成情報).Enabled = true;
					((Control)Button_GBS保存).Enabled = true;
					((Control)GroupBox_保存名設定).Enabled = true;
					if (効果音数 == 0 || (ＢＧＭ数 == 0 && 効果音数 > 0))
					{
						((Control)GroupBox_効果音設定).Enabled = false;
						RB_効果音削除しない.Checked = false;
						RB_効果音削除する.Checked = false;
					}
					else
					{
						((Control)GroupBox_効果音設定).Enabled = true;
						RB_効果音削除しない.Checked = true;
					}
					streamReader.Close();
					return;
				}
				text = streamReader.ReadLine();
			}
			タイトル表示 = true;
			クリア();
			((Control)GroupBox_タイトル選択).Enabled = true;
			GroupBox_タイトル選択.Text = "タイトル選択";
			((Control)ComboBox_タイトル選択).Enabled = true;
			ComboBox_タイトル選択.SelectedIndex = 0;
			((Control)GroupBox_GBS作成情報).Enabled = false;
			((Control)Button_GBS保存).Enabled = false;
			((Control)GroupBox_保存名設定).Enabled = false;
			((TextBoxBase)TextBox_コメント).ForeColor = Color.Black;
			TextBox_コメント.Text = "タイトルを選択して下さい。";
			streamReader.Close();
		}
	}

	private void ComboBox_タイトル選択_SelectedIndexChanged(object sender, EventArgs e)
	{
		if (!タイトル表示)
		{
			return;
		}
		StreamReader streamReader = new StreamReader(Application.StartupPath + "\\GBSDAT\\GBGBS.DAT", Encoding.GetEncoding("Shift-JIS"));
		string text = streamReader.ReadLine();
		checked
		{
			while (!Information.IsNothing((object)text))
			{
				string[] array = text.Split(new char[1] { ',' });
				string text2 = array[0];
				string text3 = array[1];
				string text4 = array[2];
				string text5 = array[3];
				string text6 = array[4];
				string text7 = array[5];
				string text8 = array[6];
				string text9 = array[7];
				string text10 = array[8];
				string text11 = array[9];
				string text12 = array[10];
				string text13 = array[11];
				string text14 = array[12];
				string text15 = array[13];
				string text16 = array[14];
				string text17 = array[15];
				string text18 = array[16];
				string text19 = array[17];
				string text20 = array[18];
				string value = array[19];
				string text21 = array[20];
				string text22 = array[21];
				string text23 = array[22];
				string text24 = array[23];
				string text25 = array[24];
				string text26 = array[25];
				string text27 = array[26];
				string text28 = array[27];
				string text29 = Conversions.ToString(ComboBox_タイトル選択.SelectedIndex);
				if (Operators.CompareString(text29, text2, false) == 0)
				{
					if (Operators.CompareString(text10, "", false) == 0)
					{
						((TextBoxBase)TextBox_コメント).ForeColor = Color.Red;
						TextBox_コメント.Text = "GBS作成テンプレートが未登録のため対応していません。[ERR:50]";
						クリア();
						((Control)GroupBox_GBS作成情報).Enabled = false;
						((Control)Button_GBS保存).Enabled = false;
						((Control)GroupBox_保存名設定).Enabled = false;
						streamReader.Close();
						break;
					}
					TextBox_GBS_タイトル.Text = text7;
					TextBox_GBS_アーティスト.Text = "<?>";
					TextBox_GBS_コピーライト.Text = text8 + " " + text9;
					ナンバー = Convert.ToInt32(text2);
					TextBox_ROM情報_タイトル.Text = text7;
					ＢＧＭ数 = Convert.ToInt32(text10, 16);
					TextBox_BGM数.Text = "1-" + Conversions.ToString(ＢＧＭ数) + " [" + Conversions.ToString(ＢＧＭ数) + "曲]";
					効果音数 = Convert.ToInt32(text11, 16);
					if (Operators.CompareString(text11, "0", false) == 0)
					{
						TextBox_効果音数.Text = "なし [0曲]";
					}
					else
					{
						TextBox_効果音数.Text = Conversions.ToString(ＢＧＭ数 + 1) + "-" + Conversions.ToString(ＢＧＭ数 + 効果音数) + " [" + Conversions.ToString(効果音数) + "曲]";
					}
					GB_サイズ = Convert.ToInt32(text26, 16);
					TextBox_GBSサイズ.Text = text26.PadLeft(4, '0');
					H3_バージョン = Convert.ToInt32(text12, 16);
					TextBox_VER.Text = text12.PadLeft(2, '0');
					H4_曲数 = Convert.ToInt32(text13, 16);
					TextBox_曲数.Text = text13.PadLeft(2, '0');
					H5_開始曲No = Convert.ToInt32(text14, 16);
					TextBox_開始曲.Text = text14.PadLeft(2, '0');
					H6_LOAD_アド1 = Convert.ToInt32(text15.Substring(2, 2), 16);
					H7_LOAD_アド2 = Convert.ToInt32(text15.Substring(0, 2), 16);
					TextBox_load.Text = text15.PadLeft(4, '0');
					H8_INIT_アド1 = Convert.ToInt32(text16.Substring(2, 2), 16);
					H9_INIT_アド2 = Convert.ToInt32(text16.Substring(0, 2), 16);
					TextBox_init.Text = text16.PadLeft(4, '0');
					HA_プレイアド1 = Convert.ToInt32(text17.Substring(2, 2), 16);
					HB_プレイアド2 = Convert.ToInt32(text17.Substring(0, 2), 16);
					TextBox_play.Text = text17.PadLeft(4, '0');
					HC_スタックアド1 = Convert.ToInt32(text18.Substring(2, 2), 16);
					HD_スタックアド2 = Convert.ToInt32(text18.Substring(0, 2), 16);
					TextBox_stak.Text = text18.PadLeft(4, '0');
					HE_ＴＭＡ = Convert.ToInt32(text19, 16);
					TextBox_TMA.Text = text19.PadLeft(2, '0');
					HF_ＴＭＣ = Convert.ToInt32(text20, 16);
					TextBox_TMC.Text = text20.PadLeft(2, '0');
					Init_開始アド = Convert.ToInt32(value, 16);
					Init_文字数 = text21.Length + 1;
					Init_データ = new byte[unchecked(Init_文字数 / 3) - 1 + 1];
					int num = 0;
					int num2 = unchecked(Init_文字数 / 3) - 1;
					for (int i = 0; i <= num2; i++)
					{
						string value2 = text21.Substring(num, 2);
						string text30 = Conversions.ToString(Convert.ToInt32(value2, 16));
						Init_データ[i] = Conversions.ToByte(text30);
						num += 3;
					}
					if (Operators.CompareString(text22, "", false) == 0)
					{
						Otherの有無 = false;
					}
					else
					{
						Otherの有無 = true;
						Other_開始アド = Convert.ToInt32(text22, 16);
						Other_文字数 = text23.Length + 1;
						Other_データ = new byte[unchecked(Other_文字数 / 3) - 1 + 1];
						num = 0;
						int num3 = unchecked(Other_文字数 / 3) - 1;
						for (int i = 0; i <= num3; i++)
						{
							string value3 = text23.Substring(num, 2);
							string text31 = Conversions.ToString(Convert.ToInt32(value3, 16));
							Other_データ[i] = Conversions.ToByte(text31);
							num += 3;
						}
					}
					if (Operators.CompareString(text24, "", false) == 0)
					{
						ソングテーブルの有無 = false;
					}
					else
					{
						ソングテーブルの有無 = true;
						ソングテーブル_開始アド = Convert.ToInt32(text24, 16);
						ソングテーブル_文字数 = text25.Length + 1;
						ソングテーブル_データ = new byte[unchecked(ソングテーブル_文字数 / 3) - 1 + 1];
						num = 0;
						int num4 = unchecked(ソングテーブル_文字数 / 3) - 1;
						for (int i = 0; i <= num4; i++)
						{
							string value4 = text25.Substring(num, 2);
							string text32 = Conversions.ToString(Convert.ToInt32(value4, 16));
							ソングテーブル_データ[i] = Conversions.ToByte(text32);
							num += 3;
						}
					}
					if (Operators.CompareString(text28, "", false) == 0)
					{
						バイト変更の有無 = false;
					}
					else
					{
						バイト変更の有無 = true;
						バイト変更_文字数 = text28.Length + 1;
						バイト変更_アド = new int[unchecked(バイト変更_文字数 / 10) - 1 + 1];
						バイト変更_データ = new byte[unchecked(バイト変更_文字数 / 10) - 1 + 1];
						num = 0;
						int num5 = unchecked(バイト変更_文字数 / 10) - 1;
						for (int i = 0; i <= num5; i++)
						{
							string value5 = text28.Substring(num, 6);
							バイト変更_アド[i] = Convert.ToInt32(value5, 16);
							num += 10;
						}
						num = 0;
						int num6 = unchecked(バイト変更_文字数 / 10) - 1;
						for (int i = 0; i <= num6; i++)
						{
							string value5 = text28.Substring(num + 7, 2);
							バイト変更_データ[i] = (byte)Convert.ToInt32(value5, 16);
							num += 10;
						}
					}
					コピーアド範囲 = text27;
					((TextBoxBase)TextBox_コメント).ForeColor = Color.Black;
					TextBox_コメント.Text = "「GBSファイル保存」をクリックして下さい。";
					((Control)GroupBox_タイトル選択).Enabled = true;
					((Control)GroupBox_GBS作成情報).Enabled = true;
					((Control)Button_GBS保存).Enabled = true;
					((Control)GroupBox_保存名設定).Enabled = true;
					if (効果音数 == 0 || (ＢＧＭ数 == 0 && 効果音数 > 0))
					{
						((Control)GroupBox_効果音設定).Enabled = false;
						RB_効果音削除しない.Checked = false;
						RB_効果音削除する.Checked = false;
					}
					else
					{
						((Control)GroupBox_効果音設定).Enabled = true;
						RB_効果音削除しない.Checked = true;
					}
					streamReader.Close();
					break;
				}
				text = streamReader.ReadLine();
			}
		}
	}

	public void クリア()
	{
		TextBox_ROM情報_タイトル.Text = "";
		TextBox_BGM数.Text = "";
		TextBox_効果音数.Text = "";
		TextBox_load.Text = "";
		TextBox_init.Text = "";
		TextBox_play.Text = "";
		TextBox_stak.Text = "";
		TextBox_GBSサイズ.Text = "";
		TextBox_VER.Text = "";
		TextBox_曲数.Text = "";
		TextBox_開始曲.Text = "";
		TextBox_TMA.Text = "";
		TextBox_TMC.Text = "";
		TextBox_GBS_タイトル.Text = "";
		TextBox_GBS_アーティスト.Text = "";
		TextBox_GBS_コピーライト.Text = "";
		RB_効果音削除しない.Checked = false;
		RB_効果音削除する.Checked = false;
	}

	public void SetCRC32Table()
	{
		CRC32Table[0] = 0;
		CRC32Table[1] = 1996959894;
		CRC32Table[2] = -301047508;
		CRC32Table[3] = -1727442502;
		CRC32Table[4] = 124634137;
		CRC32Table[5] = 1886057615;
		CRC32Table[6] = -379345611;
		CRC32Table[7] = -1637575261;
		CRC32Table[8] = 249268274;
		CRC32Table[9] = 2044508324;
		CRC32Table[10] = -522852066;
		CRC32Table[11] = -1747789432;
		CRC32Table[12] = 162941995;
		CRC32Table[13] = 2125561021;
		CRC32Table[14] = -407360249;
		CRC32Table[15] = -1866523247;
		CRC32Table[16] = 498536548;
		CRC32Table[17] = 1789927666;
		CRC32Table[18] = -205950648;
		CRC32Table[19] = -2067906082;
		CRC32Table[20] = 450548861;
		CRC32Table[21] = 1843258603;
		CRC32Table[22] = -187386543;
		CRC32Table[23] = -2083289657;
		CRC32Table[24] = 325883990;
		CRC32Table[25] = 1684777152;
		CRC32Table[26] = -43845254;
		CRC32Table[27] = -1973040660;
		CRC32Table[28] = 335633487;
		CRC32Table[29] = 1661365465;
		CRC32Table[30] = -99664541;
		CRC32Table[31] = -1928851979;
		CRC32Table[32] = 997073096;
		CRC32Table[33] = 1281953886;
		CRC32Table[34] = -715111964;
		CRC32Table[35] = -1570279054;
		CRC32Table[36] = 1006888145;
		CRC32Table[37] = 1258607687;
		CRC32Table[38] = -770865667;
		CRC32Table[39] = -1526024853;
		CRC32Table[40] = 901097722;
		CRC32Table[41] = 1119000684;
		CRC32Table[42] = -608450090;
		CRC32Table[43] = -1396901568;
		CRC32Table[44] = 853044451;
		CRC32Table[45] = 1172266101;
		CRC32Table[46] = -589951537;
		CRC32Table[47] = -1412350631;
		CRC32Table[48] = 651767980;
		CRC32Table[49] = 1373503546;
		CRC32Table[50] = -925412992;
		CRC32Table[51] = -1076862698;
		CRC32Table[52] = 565507253;
		CRC32Table[53] = 1454621731;
		CRC32Table[54] = -809855591;
		CRC32Table[55] = -1195530993;
		CRC32Table[56] = 671266974;
		CRC32Table[57] = 1594198024;
		CRC32Table[58] = -972236366;
		CRC32Table[59] = -1324619484;
		CRC32Table[60] = 795835527;
		CRC32Table[61] = 1483230225;
		CRC32Table[62] = -1050600021;
		CRC32Table[63] = -1234817731;
		CRC32Table[64] = 1994146192;
		CRC32Table[65] = 31158534;
		CRC32Table[66] = -1731059524;
		CRC32Table[67] = -271249366;
		CRC32Table[68] = 1907459465;
		CRC32Table[69] = 112637215;
		CRC32Table[70] = -1614814043;
		CRC32Table[71] = -390540237;
		CRC32Table[72] = 2013776290;
		CRC32Table[73] = 251722036;
		CRC32Table[74] = -1777751922;
		CRC32Table[75] = -519137256;
		CRC32Table[76] = 2137656763;
		CRC32Table[77] = 141376813;
		CRC32Table[78] = -1855689577;
		CRC32Table[79] = -429695999;
		CRC32Table[80] = 1802195444;
		CRC32Table[81] = 476864866;
		CRC32Table[82] = -2056965928;
		CRC32Table[83] = -228458418;
		CRC32Table[84] = 1812370925;
		CRC32Table[85] = 453092731;
		CRC32Table[86] = -2113342271;
		CRC32Table[87] = -183516073;
		CRC32Table[88] = 1706088902;
		CRC32Table[89] = 314042704;
		CRC32Table[90] = -1950435094;
		CRC32Table[91] = -54949764;
		CRC32Table[92] = 1658658271;
		CRC32Table[93] = 366619977;
		CRC32Table[94] = -1932296973;
		CRC32Table[95] = -69972891;
		CRC32Table[96] = 1303535960;
		CRC32Table[97] = 984961486;
		CRC32Table[98] = -1547960204;
		CRC32Table[99] = -725929758;
		CRC32Table[100] = 1256170817;
		CRC32Table[101] = 1037604311;
		CRC32Table[102] = -1529756563;
		CRC32Table[103] = -740887301;
		CRC32Table[104] = 1131014506;
		CRC32Table[105] = 879679996;
		CRC32Table[106] = -1385723834;
		CRC32Table[107] = -631195440;
		CRC32Table[108] = 1141124467;
		CRC32Table[109] = 855842277;
		CRC32Table[110] = -1442165665;
		CRC32Table[111] = -586318647;
		CRC32Table[112] = 1342533948;
		CRC32Table[113] = 654459306;
		CRC32Table[114] = -1106571248;
		CRC32Table[115] = -921952122;
		CRC32Table[116] = 1466479909;
		CRC32Table[117] = 544179635;
		CRC32Table[118] = -1184443383;
		CRC32Table[119] = -832445281;
		CRC32Table[120] = 1591671054;
		CRC32Table[121] = 702138776;
		CRC32Table[122] = -1328506846;
		CRC32Table[123] = -942167884;
		CRC32Table[124] = 1504918807;
		CRC32Table[125] = 783551873;
		CRC32Table[126] = -1212326853;
		CRC32Table[127] = -1061524307;
		CRC32Table[128] = -306674912;
		CRC32Table[129] = -1698712650;
		CRC32Table[130] = 62317068;
		CRC32Table[131] = 1957810842;
		CRC32Table[132] = -355121351;
		CRC32Table[133] = -1647151185;
		CRC32Table[134] = 81470997;
		CRC32Table[135] = 1943803523;
		CRC32Table[136] = -480048366;
		CRC32Table[137] = -1805370492;
		CRC32Table[138] = 225274430;
		CRC32Table[139] = 2053790376;
		CRC32Table[140] = -468791541;
		CRC32Table[141] = -1828061283;
		CRC32Table[142] = 167816743;
		CRC32Table[143] = 2097651377;
		CRC32Table[144] = -267414716;
		CRC32Table[145] = -2029476910;
		CRC32Table[146] = 503444072;
		CRC32Table[147] = 1762050814;
		CRC32Table[148] = -144550051;
		CRC32Table[149] = -2140837941;
		CRC32Table[150] = 426522225;
		CRC32Table[151] = 1852507879;
		CRC32Table[152] = -19653770;
		CRC32Table[153] = -1982649376;
		CRC32Table[154] = 282753626;
		CRC32Table[155] = 1742555852;
		CRC32Table[156] = -105259153;
		CRC32Table[157] = -1900089351;
		CRC32Table[158] = 397917763;
		CRC32Table[159] = 1622183637;
		CRC32Table[160] = -690576408;
		CRC32Table[161] = -1580100738;
		CRC32Table[162] = 953729732;
		CRC32Table[163] = 1340076626;
		CRC32Table[164] = -776247311;
		CRC32Table[165] = -1497606297;
		CRC32Table[166] = 1068828381;
		CRC32Table[167] = 1219638859;
		CRC32Table[168] = -670225446;
		CRC32Table[169] = -1358292148;
		CRC32Table[170] = 906185462;
		CRC32Table[171] = 1090812512;
		CRC32Table[172] = -547295293;
		CRC32Table[173] = -1469587627;
		CRC32Table[174] = 829329135;
		CRC32Table[175] = 1181335161;
		CRC32Table[176] = -882789492;
		CRC32Table[177] = -1134132454;
		CRC32Table[178] = 628085408;
		CRC32Table[179] = 1382605366;
		CRC32Table[180] = -871598187;
		CRC32Table[181] = -1156888829;
		CRC32Table[182] = 570562233;
		CRC32Table[183] = 1426400815;
		CRC32Table[184] = -977650754;
		CRC32Table[185] = -1296233688;
		CRC32Table[186] = 733239954;
		CRC32Table[187] = 1555261956;
		CRC32Table[188] = -1026031705;
		CRC32Table[189] = -1244606671;
		CRC32Table[190] = 752459403;
		CRC32Table[191] = 1541320221;
		CRC32Table[192] = -1687895376;
		CRC32Table[193] = -328994266;
		CRC32Table[194] = 1969922972;
		CRC32Table[195] = 40735498;
		CRC32Table[196] = -1677130071;
		CRC32Table[197] = -351390145;
		CRC32Table[198] = 1913087877;
		CRC32Table[199] = 83908371;
		CRC32Table[200] = -1782625662;
		CRC32Table[201] = -491226604;
		CRC32Table[202] = 2075208622;
		CRC32Table[203] = 213261112;
		CRC32Table[204] = -1831694693;
		CRC32Table[205] = -438977011;
		CRC32Table[206] = 2094854071;
		CRC32Table[207] = 198958881;
		CRC32Table[208] = -2032938284;
		CRC32Table[209] = -237706686;
		CRC32Table[210] = 1759359992;
		CRC32Table[211] = 534414190;
		CRC32Table[212] = -2118248755;
		CRC32Table[213] = -155638181;
		CRC32Table[214] = 1873836001;
		CRC32Table[215] = 414664567;
		CRC32Table[216] = -2012718362;
		CRC32Table[217] = -15766928;
		CRC32Table[218] = 1711684554;
		CRC32Table[219] = 285281116;
		CRC32Table[220] = -1889165569;
		CRC32Table[221] = -127750551;
		CRC32Table[222] = 1634467795;
		CRC32Table[223] = 376229701;
		CRC32Table[224] = -1609899400;
		CRC32Table[225] = -686959890;
		CRC32Table[226] = 1308918612;
		CRC32Table[227] = 956543938;
		CRC32Table[228] = -1486412191;
		CRC32Table[229] = -799009033;
		CRC32Table[230] = 1231636301;
		CRC32Table[231] = 1047427035;
		CRC32Table[232] = -1362007478;
		CRC32Table[233] = -640263460;
		CRC32Table[234] = 1088359270;
		CRC32Table[235] = 936918000;
		CRC32Table[236] = -1447252397;
		CRC32Table[237] = -558129467;
		CRC32Table[238] = 1202900863;
		CRC32Table[239] = 817233897;
		CRC32Table[240] = -1111625188;
		CRC32Table[241] = -893730166;
		CRC32Table[242] = 1404277552;
		CRC32Table[243] = 615818150;
		CRC32Table[244] = -1160759803;
		CRC32Table[245] = -841546093;
		CRC32Table[246] = 1423857449;
		CRC32Table[247] = 601450431;
		CRC32Table[248] = -1285129682;
		CRC32Table[249] = -1000256840;
		CRC32Table[250] = 1567103746;
		CRC32Table[251] = 711928724;
		CRC32Table[252] = -1274298825;
		CRC32Table[253] = -1022587231;
		CRC32Table[254] = 1510334235;
		CRC32Table[255] = 755167117;
	}

	private void Button1_Click(object sender, EventArgs e)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Invalid comparison between Unknown and I4
		//IL_053f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_0130: Unknown result type (might be due to invalid IL or missing references)
		//IL_0267: Unknown result type (might be due to invalid IL or missing references)
		//IL_0304: Unknown result type (might be due to invalid IL or missing references)
		//IL_02bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_0349: Unknown result type (might be due to invalid IL or missing references)
		//IL_03c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_042a: Unknown result type (might be due to invalid IL or missing references)
		try
		{
			OpenFileDialog val = new OpenFileDialog();
			((FileDialog)val).FileName = "";
			((FileDialog)val).InitialDirectory = "";
			((FileDialog)val).Filter = "GBSファイル(*.gbs)|*.gbs";
			((FileDialog)val).FilterIndex = 1;
			((FileDialog)val).Title = "GBSファイルを選択してください";
			((FileDialog)val).RestoreDirectory = true;
			val.CheckFileExists = true;
			((FileDialog)val).CheckPathExists = true;
			if ((int)((CommonDialog)val).ShowDialog() != 1)
			{
				return;
			}
			FileStream fileStream = new FileStream(((FileDialog)val).FileName, FileMode.Open, FileAccess.Read);
			ArDataGBS2 = new byte[checked((int)(fileStream.Length - 1) + 1)];
			BinaryReader binaryReader = new BinaryReader(fileStream);
			binaryReader.Read(ArDataGBS2, 0, ArDataGBS2.Length);
			binaryReader.Close();
			fileStream.Close();
			if (ArDataGBS2[0] != 71 || ArDataGBS2[1] != 66 || ArDataGBS2[2] != 83)
			{
				Interaction.MsgBox((object)("ファイル名：" + Path.GetFileName(((FileDialog)val).FileName) + "\r\n\r\nこのファイルはGBSファイルではありません。[ERR-GBS20]"), (MsgBoxStyle)48, (object)"ファイルエラー");
				初期エラーの初期化();
				return;
			}
			if (ArDataGBS2.Length % 256 != 0)
			{
				Interaction.MsgBox((object)("ファイル名：" + Path.GetFileName(((FileDialog)val).FileName) + "\r\n\r\nこのGBSはGBgbsで作成したGBSファイルではありません。[ERR-GBS21]"), (MsgBoxStyle)48, (object)"GBSファイルエラー");
				初期エラーの初期化();
				return;
			}
			checked
			{
				int num = ArDataGBS2[7] * 256 + ArDataGBS2[6];
				int num2 = ArDataGBS2[9] * 256 + ArDataGBS2[8];
				initdata = num2 - num + 96;
				if (ArDataGBS2[initdata] != 73 || ArDataGBS2[initdata + 1] != 78 || ArDataGBS2[initdata + 2] != 73 || ArDataGBS2[initdata + 3] != 84 || ArDataGBS2[initdata + 4] != 68 || ArDataGBS2[initdata + 5] != 65 || ArDataGBS2[initdata + 6] != 84 || ArDataGBS2[initdata + 7] != 65 || ArDataGBS2[initdata + 8] != 71 || ArDataGBS2[initdata + 9] != 66)
				{
					Interaction.MsgBox((object)("ファイル名：" + Path.GetFileName(((FileDialog)val).FileName) + "\r\n\r\nこのGBSはGBgbsで作成したGBSファイルではありません。[ERR-GBS21]"), (MsgBoxStyle)48, (object)"GBSファイルエラー");
					初期エラーの初期化();
					return;
				}
				if (ArDataGBS2[initdata + 12] == 0 && ArDataGBS2[initdata + 13] == 0)
				{
					Interaction.MsgBox((object)("ファイル名：" + Path.GetFileName(((FileDialog)val).FileName) + "\r\n\r\nこのGBSは編集するとこができません。\r\n申し訳ございません。[ERR-GBS23]"), (MsgBoxStyle)48, (object)"解析中");
					初期エラーの初期化();
					return;
				}
				if (ArDataGBS2[initdata + 14] == 0)
				{
					Interaction.MsgBox((object)("ファイル名：" + Path.GetFileName(((FileDialog)val).FileName) + "\r\n\r\nこのGBSはBGM数が「0曲」のため編集することができません。"), (MsgBoxStyle)48, (object)"編集できません");
					初期エラーの初期化();
					return;
				}
				if (ArDataGBS2[initdata + 14] == 1)
				{
					Interaction.MsgBox((object)("ファイル名：" + Path.GetFileName(((FileDialog)val).FileName) + "\r\n\r\nこのGBSはBGM数が「1曲」のため編集することができません。"), (MsgBoxStyle)48, (object)"編集できません");
					初期エラーの初期化();
					return;
				}
				if (ArDataGBS2[initdata + 14] >= 61)
				{
					Interaction.MsgBox((object)("ファイル名：" + Path.GetFileName(((FileDialog)val).FileName) + "\r\nBGM数：" + Conversions.ToString(ArDataGBS2[initdata + 14]) + "\r\n\r\nこのGBSはBGM数が「61曲以上」あるため編集することができません。\r\n対応は60曲までとなります。"), (MsgBoxStyle)48, (object)"BGM曲数オーバー");
					初期エラーの初期化();
					return;
				}
				if (タイトル数 - 1 < ArDataGBS2[initdata + 11] * 256 + ArDataGBS2[initdata + 10])
				{
					Interaction.MsgBox((object)("ファイル名：" + Path.GetFileName(((FileDialog)val).FileName) + "\r\n\r\nGBGBS.DATファイルが更新されているため、このGBSはBGM編集ができません。\r\nお手数をおかけしますが、再度GBSを自動作成してから編集しなおしてください。"), (MsgBoxStyle)48, (object)"DATファイルバージョンアップ");
					初期エラーの初期化();
					return;
				}
				初期化();
				テキスト_クリア();
				テキスト_エンブ();
				TextBox_BGM_ファイル名.Text = Path.GetFileName(((FileDialog)val).FileName);
				GBSナンバー = Conversions.ToString(ArDataGBS2[initdata + 11] * 256 + ArDataGBS2[initdata + 10]);
				GBSデータベース検索2();
				if (!エラー)
				{
					現在データ();
					使用可能ＢＧＭ();
					編集();
					((Control)GroupBox_hes情報).Enabled = true;
					((Control)GroupBox_現在曲順番).Enabled = true;
					((Control)GroupBox_曲順編集).Enabled = true;
					((Control)Button_保存).Enabled = true;
				}
				else
				{
					初期化();
					テキスト_クリア();
					テキスト_エンブ();
					((Control)GroupBox_hes情報).Enabled = false;
					((Control)GroupBox_現在曲順番).Enabled = false;
					((Control)GroupBox_曲順編集).Enabled = false;
					((Control)Button_保存).Enabled = false;
				}
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			Interaction.MsgBox((object)"エラーが発生したため現在の作業を中止します。[ERR-GBS14]", (MsgBoxStyle)16, (object)"エラー");
			初期化();
			テキスト_クリア();
			テキスト_エンブ();
			ProjectData.ClearProjectError();
		}
	}

	private void TextBox_BGM_ファイル名_DragDrop(object sender, DragEventArgs e)
	{
		//IL_050e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0122: Unknown result type (might be due to invalid IL or missing references)
		//IL_0254: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0327: Unknown result type (might be due to invalid IL or missing references)
		//IL_03a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_03fe: Unknown result type (might be due to invalid IL or missing references)
		checked
		{
			try
			{
				string path = Conversions.ToString(NewLateBinding.LateIndexGet(e.Data.GetData(DataFormats.FileDrop), new object[1] { 0 }, (string[])null));
				if (Operators.CompareString(Path.GetExtension(path), ".GBS", false) != 0 && Operators.CompareString(Path.GetExtension(path), ".gbs", false) != 0)
				{
					return;
				}
				FileStream fileStream = new FileStream(path, FileMode.Open, FileAccess.Read);
				ArDataGBS2 = new byte[(int)(fileStream.Length - 1) + 1];
				BinaryReader binaryReader = new BinaryReader(fileStream);
				binaryReader.Read(ArDataGBS2, 0, ArDataGBS2.Length);
				binaryReader.Close();
				fileStream.Close();
				if (ArDataGBS2[0] != 71 || ArDataGBS2[1] != 66 || ArDataGBS2[2] != 83)
				{
					Interaction.MsgBox((object)("ファイル名：" + Path.GetFileName(path) + "\r\n\r\nこのファイルはGBSファイルではありません。[ERR-GBS20]"), (MsgBoxStyle)48, (object)"ファイルエラー");
					初期エラーの初期化();
					return;
				}
				if (unchecked(ArDataGBS2.Length % 256) != 0)
				{
					Interaction.MsgBox((object)("ファイル名：" + Path.GetFileName(path) + "\r\n\r\nこのGBSはGBgbsで作成したGBSファイルではありません。[ERR-GBS21]"), (MsgBoxStyle)48, (object)"GBSファイルエラー");
					初期エラーの初期化();
					return;
				}
				int num = ArDataGBS2[7] * 256 + ArDataGBS2[6];
				int num2 = ArDataGBS2[9] * 256 + ArDataGBS2[8];
				initdata = num2 - num + 96;
				if (ArDataGBS2[initdata] != 73 || ArDataGBS2[initdata + 1] != 78 || ArDataGBS2[initdata + 2] != 73 || ArDataGBS2[initdata + 3] != 84 || ArDataGBS2[initdata + 4] != 68 || ArDataGBS2[initdata + 5] != 65 || ArDataGBS2[initdata + 6] != 84 || ArDataGBS2[initdata + 7] != 65 || ArDataGBS2[initdata + 8] != 71 || ArDataGBS2[initdata + 9] != 66)
				{
					Interaction.MsgBox((object)("ファイル名：" + Path.GetFileName(path) + "\r\n\r\nこのGBSはGBgbsで作成したGBSファイルではありません。[ERR-GBS21]"), (MsgBoxStyle)48, (object)"GBSファイルエラー");
					初期エラーの初期化();
					return;
				}
				if (ArDataGBS2[initdata + 12] == 0 && ArDataGBS2[initdata + 13] == 0)
				{
					Interaction.MsgBox((object)("ファイル名：" + Path.GetFileName(path) + "\r\n\r\nこのGBSは編集するとこができません。\r\n申し訳ございません。[ERR-GBS23]"), (MsgBoxStyle)48, (object)"解析中");
					初期エラーの初期化();
					return;
				}
				if (ArDataGBS2[initdata + 14] == 0)
				{
					Interaction.MsgBox((object)("ファイル名：" + Path.GetFileName(path) + "\r\n\r\nこのGBSはBGM数が「0曲」のため編集することができません。"), (MsgBoxStyle)48, (object)"編集できません");
					初期エラーの初期化();
					return;
				}
				if (ArDataGBS2[initdata + 14] == 1)
				{
					Interaction.MsgBox((object)("ファイル名：" + Path.GetFileName(path) + "\r\n\r\nこのGBSはBGM数が「1曲」のため編集することができません。"), (MsgBoxStyle)48, (object)"編集できません");
					初期エラーの初期化();
					return;
				}
				if (ArDataGBS2[initdata + 14] >= 61)
				{
					Interaction.MsgBox((object)("ファイル名：" + Path.GetFileName(path) + "\r\nBGM数：" + Conversions.ToString(ArDataGBS2[initdata + 14]) + "\r\n\r\nこのGBSはBGM数が「61曲以上」あるため編集することができません。\r\n対応は60曲までとなります。"), (MsgBoxStyle)48, (object)"BGM曲数オーバー");
					初期エラーの初期化();
					return;
				}
				if (タイトル数 - 1 < ArDataGBS2[initdata + 11] * 256 + ArDataGBS2[initdata + 10])
				{
					Interaction.MsgBox((object)("ファイル名：" + Path.GetFileName(path) + "\r\n\r\nGBGBS.DATファイルが更新されているため、このGBSはBGM編集ができません。\r\nお手数をおかけしますが、再度GBSを自動作成してから編集しなおしてください。"), (MsgBoxStyle)48, (object)"DATファイルバージョンアップ");
					初期エラーの初期化();
					return;
				}
				初期化();
				テキスト_クリア();
				テキスト_エンブ();
				TextBox_BGM_ファイル名.Text = Path.GetFileName(path);
				GBSナンバー = Conversions.ToString(ArDataGBS2[initdata + 11] * 256 + ArDataGBS2[initdata + 10]);
				GBSデータベース検索2();
				if (!エラー)
				{
					現在データ();
					使用可能ＢＧＭ();
					編集();
					((Control)GroupBox_hes情報).Enabled = true;
					((Control)GroupBox_現在曲順番).Enabled = true;
					((Control)GroupBox_曲順編集).Enabled = true;
					((Control)Button_保存).Enabled = true;
				}
				else
				{
					初期化();
					テキスト_クリア();
					テキスト_エンブ();
					((Control)GroupBox_hes情報).Enabled = false;
					((Control)GroupBox_現在曲順番).Enabled = false;
					((Control)GroupBox_曲順編集).Enabled = false;
					((Control)Button_保存).Enabled = false;
				}
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				Interaction.MsgBox((object)"エラーが発生したため現在の作業を中止します。[ERR-GBS24]", (MsgBoxStyle)16, (object)"エラー");
				初期化();
				テキスト_クリア();
				テキスト_エンブ();
				ProjectData.ClearProjectError();
			}
		}
	}

	private void TextBox_BGM_ファイル名_DragEnter(object sender, DragEventArgs e)
	{
		if (e.Data.GetDataPresent(DataFormats.FileDrop))
		{
			e.Effect = (DragDropEffects)1;
		}
	}

	private void Button3_Click_1(object sender, EventArgs e)
	{
		//IL_020b: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0090: Unknown result type (might be due to invalid IL or missing references)
		//IL_0193: Unknown result type (might be due to invalid IL or missing references)
		//IL_0199: Invalid comparison between Unknown and I4
		//IL_01ef: Unknown result type (might be due to invalid IL or missing references)
		try
		{
			checked
			{
				GBS編集データ = new byte[ArDataGBS2[initdata + 14] - 1 + 1];
				空白 = false;
				曲の有無 = false;
				入力エラー確認();
				if (空白)
				{
					Interaction.MsgBox((object)("「トラックNo." + Conversions.ToString(エラーＮｏ) + "」が何も入力されていません。\r使用可能Noを入力してください。"), (MsgBoxStyle)48, (object)"入力エラー");
					return;
				}
				if (!曲の有無)
				{
					Interaction.MsgBox((object)("「トラックNo." + Conversions.ToString(エラーＮｏ) + "」の入力ミスです。\r使用可能Noを入力してください。"), (MsgBoxStyle)48, (object)"入力ミス");
					return;
				}
				GBS保存データ = new byte[ArDataGBS2.Length - 1 + 1];
				int num = ArDataGBS2.Length - 1;
				for (int i = 0; i <= num; i++)
				{
					GBS保存データ[i] = ArDataGBS2[i];
				}
				int num2 = ArDataGBS2[initdata + 13] * 256 + ArDataGBS2[initdata + 12];
				int num3 = 0;
				int num4 = num2 + ArDataGBS2[initdata + 14] - 1;
				for (int i = num2; i <= num4; i++)
				{
					GBS保存データ[i] = GBS編集データ[num3];
					num3++;
				}
				((FileDialog)SaveFileDialog1).FileName = Path.GetFileNameWithoutExtension(TextBox_BGM_ファイル名.Text + "(曲順編集)");
				((FileDialog)SaveFileDialog1).Title = "保存するファイル名を入力して下さい。";
				((FileDialog)SaveFileDialog1).AddExtension = true;
				((FileDialog)SaveFileDialog1).Filter = "GBSファイル(*.gbs)|*.gbs";
			}
			if ((int)((CommonDialog)SaveFileDialog1).ShowDialog() == 1)
			{
				string fileName = ((FileDialog)SaveFileDialog1).FileName;
				FileStream fileStream = new FileStream(fileName, FileMode.Create, FileAccess.Write);
				fileStream.Write(GBS保存データ, 0, GBS保存データ.Length);
				fileStream.Close();
				Interaction.MsgBox((object)("出力先：" + ((FileDialog)SaveFileDialog1).FileName + "\r\n\r\nBGM曲順を変更しました。"), (MsgBoxStyle)64, (object)"曲順変更");
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			Interaction.MsgBox((object)"エラーが発生したため現在の作業を中止します。[ERR-GBS30]", (MsgBoxStyle)16, (object)"エラー");
			ProjectData.ClearProjectError();
		}
	}

	public void 初期化()
	{
		ListView_現在BGM.Items.Clear();
		ListView_可能BGM.Items.Clear();
		TextBox_BGM_タイトル.Text = "";
		TextBox_BGM_BGM数.Text = "";
		TextBox_BGM_効果音数.Text = "";
	}

	public void テキスト_クリア()
	{
		TextBox1.Text = "";
		TextBox2.Text = "";
		TextBox3.Text = "";
		TextBox4.Text = "";
		TextBox5.Text = "";
		TextBox6.Text = "";
		TextBox7.Text = "";
		TextBox8.Text = "";
		TextBox9.Text = "";
		TextBox10.Text = "";
		TextBox11.Text = "";
		TextBox12.Text = "";
		TextBox13.Text = "";
		TextBox14.Text = "";
		TextBox15.Text = "";
		TextBox16.Text = "";
		TextBox17.Text = "";
		TextBox18.Text = "";
		TextBox19.Text = "";
		TextBox20.Text = "";
		TextBox21.Text = "";
		TextBox22.Text = "";
		TextBox23.Text = "";
		TextBox24.Text = "";
		TextBox25.Text = "";
		TextBox26.Text = "";
		TextBox27.Text = "";
		TextBox28.Text = "";
		TextBox29.Text = "";
		TextBox30.Text = "";
		TextBox31.Text = "";
		TextBox32.Text = "";
		TextBox33.Text = "";
		TextBox34.Text = "";
		TextBox35.Text = "";
		TextBox36.Text = "";
		TextBox37.Text = "";
		TextBox38.Text = "";
		TextBox39.Text = "";
		TextBox40.Text = "";
		TextBox41.Text = "";
		TextBox42.Text = "";
		TextBox43.Text = "";
		TextBox44.Text = "";
		TextBox45.Text = "";
		TextBox46.Text = "";
		TextBox47.Text = "";
		TextBox48.Text = "";
		TextBox49.Text = "";
		TextBox50.Text = "";
		TextBox51.Text = "";
		TextBox52.Text = "";
		TextBox53.Text = "";
		TextBox54.Text = "";
		TextBox55.Text = "";
		TextBox56.Text = "";
		TextBox57.Text = "";
		TextBox58.Text = "";
		TextBox59.Text = "";
		TextBox60.Text = "";
	}

	public void テキスト_エンブ()
	{
		((Control)TextBox1).Enabled = false;
		((Control)TextBox2).Enabled = false;
		((Control)TextBox3).Enabled = false;
		((Control)TextBox4).Enabled = false;
		((Control)TextBox5).Enabled = false;
		((Control)TextBox6).Enabled = false;
		((Control)TextBox7).Enabled = false;
		((Control)TextBox8).Enabled = false;
		((Control)TextBox9).Enabled = false;
		((Control)TextBox10).Enabled = false;
		((Control)TextBox11).Enabled = false;
		((Control)TextBox12).Enabled = false;
		((Control)TextBox13).Enabled = false;
		((Control)TextBox14).Enabled = false;
		((Control)TextBox15).Enabled = false;
		((Control)TextBox16).Enabled = false;
		((Control)TextBox17).Enabled = false;
		((Control)TextBox18).Enabled = false;
		((Control)TextBox19).Enabled = false;
		((Control)TextBox20).Enabled = false;
		((Control)TextBox21).Enabled = false;
		((Control)TextBox22).Enabled = false;
		((Control)TextBox23).Enabled = false;
		((Control)TextBox24).Enabled = false;
		((Control)TextBox25).Enabled = false;
		((Control)TextBox26).Enabled = false;
		((Control)TextBox27).Enabled = false;
		((Control)TextBox28).Enabled = false;
		((Control)TextBox29).Enabled = false;
		((Control)TextBox30).Enabled = false;
		((Control)TextBox31).Enabled = false;
		((Control)TextBox32).Enabled = false;
		((Control)TextBox33).Enabled = false;
		((Control)TextBox34).Enabled = false;
		((Control)TextBox35).Enabled = false;
		((Control)TextBox36).Enabled = false;
		((Control)TextBox37).Enabled = false;
		((Control)TextBox38).Enabled = false;
		((Control)TextBox39).Enabled = false;
		((Control)TextBox40).Enabled = false;
		((Control)TextBox41).Enabled = false;
		((Control)TextBox42).Enabled = false;
		((Control)TextBox43).Enabled = false;
		((Control)TextBox44).Enabled = false;
		((Control)TextBox45).Enabled = false;
		((Control)TextBox46).Enabled = false;
		((Control)TextBox47).Enabled = false;
		((Control)TextBox48).Enabled = false;
		((Control)TextBox49).Enabled = false;
		((Control)TextBox50).Enabled = false;
		((Control)TextBox51).Enabled = false;
		((Control)TextBox52).Enabled = false;
		((Control)TextBox53).Enabled = false;
		((Control)TextBox54).Enabled = false;
		((Control)TextBox55).Enabled = false;
		((Control)TextBox56).Enabled = false;
		((Control)TextBox57).Enabled = false;
		((Control)TextBox58).Enabled = false;
		((Control)TextBox59).Enabled = false;
		((Control)TextBox60).Enabled = false;
	}

	public void 初期エラーの初期化()
	{
		初期化();
		テキスト_クリア();
		テキスト_エンブ();
		TextBox_BGM_ファイル名.Text = "";
		((Control)GroupBox_hes情報).Enabled = false;
		((Control)GroupBox_現在曲順番).Enabled = false;
		((Control)GroupBox_曲順編集).Enabled = false;
	}

	public void GBSデータベース検索2()
	{
		//IL_009f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e5: Unknown result type (might be due to invalid IL or missing references)
		StreamReader streamReader = new StreamReader(Application.StartupPath + "\\GBSDAT\\GBGBS.DAT", Encoding.GetEncoding("Shift-JIS"));
		string text = streamReader.ReadLine();
		エラー = false;
		checked
		{
			while (!Information.IsNothing((object)text))
			{
				string[] array = text.Split(new char[1] { ',' });
				string text2 = array[0];
				string text3 = array[5];
				string text4 = array[8];
				string value = array[9];
				string value2 = array[10];
				string text5 = array[23];
				string text6 = array[24];
				if (Operators.CompareString(text2, GBSナンバー, false) == 0)
				{
					if (Operators.CompareString(text4, "", false) == 0)
					{
						Interaction.MsgBox((object)"GBGBS.DATファイルが更新されているため、このGBSはBGM編集ができません。\rお手数をおかけしますが、再度GBSを自動作成してから編集しなおしてください。[ERR-GBS40]", (MsgBoxStyle)48, (object)"DATファイルバージョンアップ");
						エラー = true;
						streamReader.Close();
					}
					else if (Convert.ToInt32(value2) != ArDataGBS2[3])
					{
						Interaction.MsgBox((object)"このGBSはバージョンアップされているためBGM編集はできません。\rお手数をおかけしますが、再度GBSを自動作成してから編集しなおしてください。[ERR-GBS41]", (MsgBoxStyle)48, (object)"GBSデータバージョンアップ");
						エラー = true;
						streamReader.Close();
					}
					else if (Convert.ToInt32(text4, 16) == ArDataGBS2[initdata + 14] && Convert.ToInt32(value, 16) == ArDataGBS2[initdata + 15])
					{
						TextBox_BGM_タイトル.Text = text3;
						ＢＧＭ数_DB = Convert.ToInt32(text4, 16);
						TextBox_BGM_BGM数.Text = Conversions.ToString(ＢＧＭ数_DB);
						TextBox_BGM_効果音数.Text = Conversions.ToString(Convert.ToInt32(value, 16));
						曲データ = new byte[ＢＧＭ数_DB - 1 + 1];
						int num = 0;
						int num2 = ＢＧＭ数_DB - 1;
						for (int i = 0; i <= num2; i++)
						{
							string value3 = text6.Substring(num, 2);
							string text7 = Conversions.ToString(Convert.ToInt32(value3, 16));
							曲データ[i] = Conversions.ToByte(text7);
							num += 3;
						}
						streamReader.Close();
					}
					else
					{
						Interaction.MsgBox((object)"GBGBS.DATファイルが更新されているため、このGBSはBGM編集ができません。\rお手数をおかけしますが、再度HESを自動作成してから編集しなおしてください。[ERR-GBS42]", (MsgBoxStyle)48, (object)"DATファイルバージョンアップ");
						エラー = true;
						streamReader.Close();
					}
					return;
				}
				text = streamReader.ReadLine();
			}
			streamReader.Close();
		}
	}

	public void 現在データ()
	{
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Expected O, but got Unknown
		checked
		{
			int num = ArDataGBS2[initdata + 13] * 256 + ArDataGBS2[initdata + 12];
			int num2 = 1;
			int num3 = num + ArDataGBS2[initdata + 14] - 1;
			for (int i = num; i <= num3; i++)
			{
				string[] array = new string[2]
				{
					Conversions.ToString(num2),
					Conversions.ToString(ArDataGBS2[i])
				};
				ListView_現在BGM.Items.Add(new ListViewItem(array));
				num2++;
			}
		}
	}

	public void 使用可能ＢＧＭ()
	{
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Expected O, but got Unknown
		checked
		{
			int num = ＢＧＭ数_DB - 1;
			for (int i = 0; i <= num; i++)
			{
				string[] array = new string[1] { Conversions.ToString(曲データ[i]) };
				ListView_可能BGM.Items.Add(new ListViewItem(array));
			}
		}
	}

	public void 編集()
	{
		switch (ArDataGBS2[checked(initdata + 14)])
		{
		case 1:
			((Control)TextBox1).Enabled = true;
			break;
		case 2:
			((Control)TextBox1).Enabled = true;
			((Control)TextBox2).Enabled = true;
			break;
		case 3:
			((Control)TextBox1).Enabled = true;
			((Control)TextBox2).Enabled = true;
			((Control)TextBox3).Enabled = true;
			break;
		case 4:
			((Control)TextBox1).Enabled = true;
			((Control)TextBox2).Enabled = true;
			((Control)TextBox3).Enabled = true;
			((Control)TextBox4).Enabled = true;
			break;
		case 5:
			((Control)TextBox1).Enabled = true;
			((Control)TextBox2).Enabled = true;
			((Control)TextBox3).Enabled = true;
			((Control)TextBox4).Enabled = true;
			((Control)TextBox5).Enabled = true;
			break;
		case 6:
			((Control)TextBox1).Enabled = true;
			((Control)TextBox2).Enabled = true;
			((Control)TextBox3).Enabled = true;
			((Control)TextBox4).Enabled = true;
			((Control)TextBox5).Enabled = true;
			((Control)TextBox6).Enabled = true;
			break;
		case 7:
			((Control)TextBox1).Enabled = true;
			((Control)TextBox2).Enabled = true;
			((Control)TextBox3).Enabled = true;
			((Control)TextBox4).Enabled = true;
			((Control)TextBox5).Enabled = true;
			((Control)TextBox6).Enabled = true;
			((Control)TextBox7).Enabled = true;
			break;
		case 8:
			((Control)TextBox1).Enabled = true;
			((Control)TextBox2).Enabled = true;
			((Control)TextBox3).Enabled = true;
			((Control)TextBox4).Enabled = true;
			((Control)TextBox5).Enabled = true;
			((Control)TextBox6).Enabled = true;
			((Control)TextBox7).Enabled = true;
			((Control)TextBox8).Enabled = true;
			break;
		case 9:
			((Control)TextBox1).Enabled = true;
			((Control)TextBox2).Enabled = true;
			((Control)TextBox3).Enabled = true;
			((Control)TextBox4).Enabled = true;
			((Control)TextBox5).Enabled = true;
			((Control)TextBox6).Enabled = true;
			((Control)TextBox7).Enabled = true;
			((Control)TextBox8).Enabled = true;
			((Control)TextBox9).Enabled = true;
			break;
		case 10:
			((Control)TextBox1).Enabled = true;
			((Control)TextBox2).Enabled = true;
			((Control)TextBox3).Enabled = true;
			((Control)TextBox4).Enabled = true;
			((Control)TextBox5).Enabled = true;
			((Control)TextBox6).Enabled = true;
			((Control)TextBox7).Enabled = true;
			((Control)TextBox8).Enabled = true;
			((Control)TextBox9).Enabled = true;
			((Control)TextBox10).Enabled = true;
			break;
		case 11:
			((Control)TextBox1).Enabled = true;
			((Control)TextBox2).Enabled = true;
			((Control)TextBox3).Enabled = true;
			((Control)TextBox4).Enabled = true;
			((Control)TextBox5).Enabled = true;
			((Control)TextBox6).Enabled = true;
			((Control)TextBox7).Enabled = true;
			((Control)TextBox8).Enabled = true;
			((Control)TextBox9).Enabled = true;
			((Control)TextBox10).Enabled = true;
			((Control)TextBox11).Enabled = true;
			break;
		case 12:
			((Control)TextBox1).Enabled = true;
			((Control)TextBox2).Enabled = true;
			((Control)TextBox3).Enabled = true;
			((Control)TextBox4).Enabled = true;
			((Control)TextBox5).Enabled = true;
			((Control)TextBox6).Enabled = true;
			((Control)TextBox7).Enabled = true;
			((Control)TextBox8).Enabled = true;
			((Control)TextBox9).Enabled = true;
			((Control)TextBox10).Enabled = true;
			((Control)TextBox11).Enabled = true;
			((Control)TextBox12).Enabled = true;
			break;
		case 13:
			((Control)TextBox1).Enabled = true;
			((Control)TextBox2).Enabled = true;
			((Control)TextBox3).Enabled = true;
			((Control)TextBox4).Enabled = true;
			((Control)TextBox5).Enabled = true;
			((Control)TextBox6).Enabled = true;
			((Control)TextBox7).Enabled = true;
			((Control)TextBox8).Enabled = true;
			((Control)TextBox9).Enabled = true;
			((Control)TextBox10).Enabled = true;
			((Control)TextBox11).Enabled = true;
			((Control)TextBox12).Enabled = true;
			((Control)TextBox13).Enabled = true;
			break;
		case 14:
			((Control)TextBox1).Enabled = true;
			((Control)TextBox2).Enabled = true;
			((Control)TextBox3).Enabled = true;
			((Control)TextBox4).Enabled = true;
			((Control)TextBox5).Enabled = true;
			((Control)TextBox6).Enabled = true;
			((Control)TextBox7).Enabled = true;
			((Control)TextBox8).Enabled = true;
			((Control)TextBox9).Enabled = true;
			((Control)TextBox10).Enabled = true;
			((Control)TextBox11).Enabled = true;
			((Control)TextBox12).Enabled = true;
			((Control)TextBox13).Enabled = true;
			((Control)TextBox14).Enabled = true;
			break;
		case 15:
			((Control)TextBox1).Enabled = true;
			((Control)TextBox2).Enabled = true;
			((Control)TextBox3).Enabled = true;
			((Control)TextBox4).Enabled = true;
			((Control)TextBox5).Enabled = true;
			((Control)TextBox6).Enabled = true;
			((Control)TextBox7).Enabled = true;
			((Control)TextBox8).Enabled = true;
			((Control)TextBox9).Enabled = true;
			((Control)TextBox10).Enabled = true;
			((Control)TextBox11).Enabled = true;
			((Control)TextBox12).Enabled = true;
			((Control)TextBox13).Enabled = true;
			((Control)TextBox14).Enabled = true;
			((Control)TextBox15).Enabled = true;
			break;
		case 16:
			((Control)TextBox1).Enabled = true;
			((Control)TextBox2).Enabled = true;
			((Control)TextBox3).Enabled = true;
			((Control)TextBox4).Enabled = true;
			((Control)TextBox5).Enabled = true;
			((Control)TextBox6).Enabled = true;
			((Control)TextBox7).Enabled = true;
			((Control)TextBox8).Enabled = true;
			((Control)TextBox9).Enabled = true;
			((Control)TextBox10).Enabled = true;
			((Control)TextBox11).Enabled = true;
			((Control)TextBox12).Enabled = true;
			((Control)TextBox13).Enabled = true;
			((Control)TextBox14).Enabled = true;
			((Control)TextBox15).Enabled = true;
			((Control)TextBox16).Enabled = true;
			break;
		case 17:
			((Control)TextBox1).Enabled = true;
			((Control)TextBox2).Enabled = true;
			((Control)TextBox3).Enabled = true;
			((Control)TextBox4).Enabled = true;
			((Control)TextBox5).Enabled = true;
			((Control)TextBox6).Enabled = true;
			((Control)TextBox7).Enabled = true;
			((Control)TextBox8).Enabled = true;
			((Control)TextBox9).Enabled = true;
			((Control)TextBox10).Enabled = true;
			((Control)TextBox11).Enabled = true;
			((Control)TextBox12).Enabled = true;
			((Control)TextBox13).Enabled = true;
			((Control)TextBox14).Enabled = true;
			((Control)TextBox15).Enabled = true;
			((Control)TextBox16).Enabled = true;
			((Control)TextBox17).Enabled = true;
			break;
		case 18:
			((Control)TextBox1).Enabled = true;
			((Control)TextBox2).Enabled = true;
			((Control)TextBox3).Enabled = true;
			((Control)TextBox4).Enabled = true;
			((Control)TextBox5).Enabled = true;
			((Control)TextBox6).Enabled = true;
			((Control)TextBox7).Enabled = true;
			((Control)TextBox8).Enabled = true;
			((Control)TextBox9).Enabled = true;
			((Control)TextBox10).Enabled = true;
			((Control)TextBox11).Enabled = true;
			((Control)TextBox12).Enabled = true;
			((Control)TextBox13).Enabled = true;
			((Control)TextBox14).Enabled = true;
			((Control)TextBox15).Enabled = true;
			((Control)TextBox16).Enabled = true;
			((Control)TextBox17).Enabled = true;
			((Control)TextBox18).Enabled = true;
			break;
		case 19:
			((Control)TextBox1).Enabled = true;
			((Control)TextBox2).Enabled = true;
			((Control)TextBox3).Enabled = true;
			((Control)TextBox4).Enabled = true;
			((Control)TextBox5).Enabled = true;
			((Control)TextBox6).Enabled = true;
			((Control)TextBox7).Enabled = true;
			((Control)TextBox8).Enabled = true;
			((Control)TextBox9).Enabled = true;
			((Control)TextBox10).Enabled = true;
			((Control)TextBox11).Enabled = true;
			((Control)TextBox12).Enabled = true;
			((Control)TextBox13).Enabled = true;
			((Control)TextBox14).Enabled = true;
			((Control)TextBox15).Enabled = true;
			((Control)TextBox16).Enabled = true;
			((Control)TextBox17).Enabled = true;
			((Control)TextBox18).Enabled = true;
			((Control)TextBox19).Enabled = true;
			break;
		case 20:
			((Control)TextBox1).Enabled = true;
			((Control)TextBox2).Enabled = true;
			((Control)TextBox3).Enabled = true;
			((Control)TextBox4).Enabled = true;
			((Control)TextBox5).Enabled = true;
			((Control)TextBox6).Enabled = true;
			((Control)TextBox7).Enabled = true;
			((Control)TextBox8).Enabled = true;
			((Control)TextBox9).Enabled = true;
			((Control)TextBox10).Enabled = true;
			((Control)TextBox11).Enabled = true;
			((Control)TextBox12).Enabled = true;
			((Control)TextBox13).Enabled = true;
			((Control)TextBox14).Enabled = true;
			((Control)TextBox15).Enabled = true;
			((Control)TextBox16).Enabled = true;
			((Control)TextBox17).Enabled = true;
			((Control)TextBox18).Enabled = true;
			((Control)TextBox19).Enabled = true;
			((Control)TextBox20).Enabled = true;
			break;
		case 21:
			((Control)TextBox1).Enabled = true;
			((Control)TextBox2).Enabled = true;
			((Control)TextBox3).Enabled = true;
			((Control)TextBox4).Enabled = true;
			((Control)TextBox5).Enabled = true;
			((Control)TextBox6).Enabled = true;
			((Control)TextBox7).Enabled = true;
			((Control)TextBox8).Enabled = true;
			((Control)TextBox9).Enabled = true;
			((Control)TextBox10).Enabled = true;
			((Control)TextBox11).Enabled = true;
			((Control)TextBox12).Enabled = true;
			((Control)TextBox13).Enabled = true;
			((Control)TextBox14).Enabled = true;
			((Control)TextBox15).Enabled = true;
			((Control)TextBox16).Enabled = true;
			((Control)TextBox17).Enabled = true;
			((Control)TextBox18).Enabled = true;
			((Control)TextBox19).Enabled = true;
			((Control)TextBox20).Enabled = true;
			((Control)TextBox21).Enabled = true;
			break;
		case 22:
			((Control)TextBox1).Enabled = true;
			((Control)TextBox2).Enabled = true;
			((Control)TextBox3).Enabled = true;
			((Control)TextBox4).Enabled = true;
			((Control)TextBox5).Enabled = true;
			((Control)TextBox6).Enabled = true;
			((Control)TextBox7).Enabled = true;
			((Control)TextBox8).Enabled = true;
			((Control)TextBox9).Enabled = true;
			((Control)TextBox10).Enabled = true;
			((Control)TextBox11).Enabled = true;
			((Control)TextBox12).Enabled = true;
			((Control)TextBox13).Enabled = true;
			((Control)TextBox14).Enabled = true;
			((Control)TextBox15).Enabled = true;
			((Control)TextBox16).Enabled = true;
			((Control)TextBox17).Enabled = true;
			((Control)TextBox18).Enabled = true;
			((Control)TextBox19).Enabled = true;
			((Control)TextBox20).Enabled = true;
			((Control)TextBox21).Enabled = true;
			((Control)TextBox22).Enabled = true;
			break;
		case 23:
			((Control)TextBox1).Enabled = true;
			((Control)TextBox2).Enabled = true;
			((Control)TextBox3).Enabled = true;
			((Control)TextBox4).Enabled = true;
			((Control)TextBox5).Enabled = true;
			((Control)TextBox6).Enabled = true;
			((Control)TextBox7).Enabled = true;
			((Control)TextBox8).Enabled = true;
			((Control)TextBox9).Enabled = true;
			((Control)TextBox10).Enabled = true;
			((Control)TextBox11).Enabled = true;
			((Control)TextBox12).Enabled = true;
			((Control)TextBox13).Enabled = true;
			((Control)TextBox14).Enabled = true;
			((Control)TextBox15).Enabled = true;
			((Control)TextBox16).Enabled = true;
			((Control)TextBox17).Enabled = true;
			((Control)TextBox18).Enabled = true;
			((Control)TextBox19).Enabled = true;
			((Control)TextBox20).Enabled = true;
			((Control)TextBox21).Enabled = true;
			((Control)TextBox22).Enabled = true;
			((Control)TextBox23).Enabled = true;
			break;
		case 24:
			((Control)TextBox1).Enabled = true;
			((Control)TextBox2).Enabled = true;
			((Control)TextBox3).Enabled = true;
			((Control)TextBox4).Enabled = true;
			((Control)TextBox5).Enabled = true;
			((Control)TextBox6).Enabled = true;
			((Control)TextBox7).Enabled = true;
			((Control)TextBox8).Enabled = true;
			((Control)TextBox9).Enabled = true;
			((Control)TextBox10).Enabled = true;
			((Control)TextBox11).Enabled = true;
			((Control)TextBox12).Enabled = true;
			((Control)TextBox13).Enabled = true;
			((Control)TextBox14).Enabled = true;
			((Control)TextBox15).Enabled = true;
			((Control)TextBox16).Enabled = true;
			((Control)TextBox17).Enabled = true;
			((Control)TextBox18).Enabled = true;
			((Control)TextBox19).Enabled = true;
			((Control)TextBox20).Enabled = true;
			((Control)TextBox21).Enabled = true;
			((Control)TextBox22).Enabled = true;
			((Control)TextBox23).Enabled = true;
			((Control)TextBox24).Enabled = true;
			break;
		case 25:
			((Control)TextBox1).Enabled = true;
			((Control)TextBox2).Enabled = true;
			((Control)TextBox3).Enabled = true;
			((Control)TextBox4).Enabled = true;
			((Control)TextBox5).Enabled = true;
			((Control)TextBox6).Enabled = true;
			((Control)TextBox7).Enabled = true;
			((Control)TextBox8).Enabled = true;
			((Control)TextBox9).Enabled = true;
			((Control)TextBox10).Enabled = true;
			((Control)TextBox11).Enabled = true;
			((Control)TextBox12).Enabled = true;
			((Control)TextBox13).Enabled = true;
			((Control)TextBox14).Enabled = true;
			((Control)TextBox15).Enabled = true;
			((Control)TextBox16).Enabled = true;
			((Control)TextBox17).Enabled = true;
			((Control)TextBox18).Enabled = true;
			((Control)TextBox19).Enabled = true;
			((Control)TextBox20).Enabled = true;
			((Control)TextBox21).Enabled = true;
			((Control)TextBox22).Enabled = true;
			((Control)TextBox23).Enabled = true;
			((Control)TextBox24).Enabled = true;
			((Control)TextBox25).Enabled = true;
			break;
		case 26:
			((Control)TextBox1).Enabled = true;
			((Control)TextBox2).Enabled = true;
			((Control)TextBox3).Enabled = true;
			((Control)TextBox4).Enabled = true;
			((Control)TextBox5).Enabled = true;
			((Control)TextBox6).Enabled = true;
			((Control)TextBox7).Enabled = true;
			((Control)TextBox8).Enabled = true;
			((Control)TextBox9).Enabled = true;
			((Control)TextBox10).Enabled = true;
			((Control)TextBox11).Enabled = true;
			((Control)TextBox12).Enabled = true;
			((Control)TextBox13).Enabled = true;
			((Control)TextBox14).Enabled = true;
			((Control)TextBox15).Enabled = true;
			((Control)TextBox16).Enabled = true;
			((Control)TextBox17).Enabled = true;
			((Control)TextBox18).Enabled = true;
			((Control)TextBox19).Enabled = true;
			((Control)TextBox20).Enabled = true;
			((Control)TextBox21).Enabled = true;
			((Control)TextBox22).Enabled = true;
			((Control)TextBox23).Enabled = true;
			((Control)TextBox24).Enabled = true;
			((Control)TextBox25).Enabled = true;
			((Control)TextBox26).Enabled = true;
			break;
		case 27:
			((Control)TextBox1).Enabled = true;
			((Control)TextBox2).Enabled = true;
			((Control)TextBox3).Enabled = true;
			((Control)TextBox4).Enabled = true;
			((Control)TextBox5).Enabled = true;
			((Control)TextBox6).Enabled = true;
			((Control)TextBox7).Enabled = true;
			((Control)TextBox8).Enabled = true;
			((Control)TextBox9).Enabled = true;
			((Control)TextBox10).Enabled = true;
			((Control)TextBox11).Enabled = true;
			((Control)TextBox12).Enabled = true;
			((Control)TextBox13).Enabled = true;
			((Control)TextBox14).Enabled = true;
			((Control)TextBox15).Enabled = true;
			((Control)TextBox16).Enabled = true;
			((Control)TextBox17).Enabled = true;
			((Control)TextBox18).Enabled = true;
			((Control)TextBox19).Enabled = true;
			((Control)TextBox20).Enabled = true;
			((Control)TextBox21).Enabled = true;
			((Control)TextBox22).Enabled = true;
			((Control)TextBox23).Enabled = true;
			((Control)TextBox24).Enabled = true;
			((Control)TextBox25).Enabled = true;
			((Control)TextBox26).Enabled = true;
			((Control)TextBox27).Enabled = true;
			break;
		case 28:
			((Control)TextBox1).Enabled = true;
			((Control)TextBox2).Enabled = true;
			((Control)TextBox3).Enabled = true;
			((Control)TextBox4).Enabled = true;
			((Control)TextBox5).Enabled = true;
			((Control)TextBox6).Enabled = true;
			((Control)TextBox7).Enabled = true;
			((Control)TextBox8).Enabled = true;
			((Control)TextBox9).Enabled = true;
			((Control)TextBox10).Enabled = true;
			((Control)TextBox11).Enabled = true;
			((Control)TextBox12).Enabled = true;
			((Control)TextBox13).Enabled = true;
			((Control)TextBox14).Enabled = true;
			((Control)TextBox15).Enabled = true;
			((Control)TextBox16).Enabled = true;
			((Control)TextBox17).Enabled = true;
			((Control)TextBox18).Enabled = true;
			((Control)TextBox19).Enabled = true;
			((Control)TextBox20).Enabled = true;
			((Control)TextBox21).Enabled = true;
			((Control)TextBox22).Enabled = true;
			((Control)TextBox23).Enabled = true;
			((Control)TextBox24).Enabled = true;
			((Control)TextBox25).Enabled = true;
			((Control)TextBox26).Enabled = true;
			((Control)TextBox27).Enabled = true;
			((Control)TextBox28).Enabled = true;
			break;
		case 29:
			((Control)TextBox1).Enabled = true;
			((Control)TextBox2).Enabled = true;
			((Control)TextBox3).Enabled = true;
			((Control)TextBox4).Enabled = true;
			((Control)TextBox5).Enabled = true;
			((Control)TextBox6).Enabled = true;
			((Control)TextBox7).Enabled = true;
			((Control)TextBox8).Enabled = true;
			((Control)TextBox9).Enabled = true;
			((Control)TextBox10).Enabled = true;
			((Control)TextBox11).Enabled = true;
			((Control)TextBox12).Enabled = true;
			((Control)TextBox13).Enabled = true;
			((Control)TextBox14).Enabled = true;
			((Control)TextBox15).Enabled = true;
			((Control)TextBox16).Enabled = true;
			((Control)TextBox17).Enabled = true;
			((Control)TextBox18).Enabled = true;
			((Control)TextBox19).Enabled = true;
			((Control)TextBox20).Enabled = true;
			((Control)TextBox21).Enabled = true;
			((Control)TextBox22).Enabled = true;
			((Control)TextBox23).Enabled = true;
			((Control)TextBox24).Enabled = true;
			((Control)TextBox25).Enabled = true;
			((Control)TextBox26).Enabled = true;
			((Control)TextBox27).Enabled = true;
			((Control)TextBox28).Enabled = true;
			((Control)TextBox29).Enabled = true;
			break;
		case 30:
			((Control)TextBox1).Enabled = true;
			((Control)TextBox2).Enabled = true;
			((Control)TextBox3).Enabled = true;
			((Control)TextBox4).Enabled = true;
			((Control)TextBox5).Enabled = true;
			((Control)TextBox6).Enabled = true;
			((Control)TextBox7).Enabled = true;
			((Control)TextBox8).Enabled = true;
			((Control)TextBox9).Enabled = true;
			((Control)TextBox10).Enabled = true;
			((Control)TextBox11).Enabled = true;
			((Control)TextBox12).Enabled = true;
			((Control)TextBox13).Enabled = true;
			((Control)TextBox14).Enabled = true;
			((Control)TextBox15).Enabled = true;
			((Control)TextBox16).Enabled = true;
			((Control)TextBox17).Enabled = true;
			((Control)TextBox18).Enabled = true;
			((Control)TextBox19).Enabled = true;
			((Control)TextBox20).Enabled = true;
			((Control)TextBox21).Enabled = true;
			((Control)TextBox22).Enabled = true;
			((Control)TextBox23).Enabled = true;
			((Control)TextBox24).Enabled = true;
			((Control)TextBox25).Enabled = true;
			((Control)TextBox26).Enabled = true;
			((Control)TextBox27).Enabled = true;
			((Control)TextBox28).Enabled = true;
			((Control)TextBox29).Enabled = true;
			((Control)TextBox30).Enabled = true;
			break;
		case 31:
			((Control)TextBox1).Enabled = true;
			((Control)TextBox2).Enabled = true;
			((Control)TextBox3).Enabled = true;
			((Control)TextBox4).Enabled = true;
			((Control)TextBox5).Enabled = true;
			((Control)TextBox6).Enabled = true;
			((Control)TextBox7).Enabled = true;
			((Control)TextBox8).Enabled = true;
			((Control)TextBox9).Enabled = true;
			((Control)TextBox10).Enabled = true;
			((Control)TextBox11).Enabled = true;
			((Control)TextBox12).Enabled = true;
			((Control)TextBox13).Enabled = true;
			((Control)TextBox14).Enabled = true;
			((Control)TextBox15).Enabled = true;
			((Control)TextBox16).Enabled = true;
			((Control)TextBox17).Enabled = true;
			((Control)TextBox18).Enabled = true;
			((Control)TextBox19).Enabled = true;
			((Control)TextBox20).Enabled = true;
			((Control)TextBox21).Enabled = true;
			((Control)TextBox22).Enabled = true;
			((Control)TextBox23).Enabled = true;
			((Control)TextBox24).Enabled = true;
			((Control)TextBox25).Enabled = true;
			((Control)TextBox26).Enabled = true;
			((Control)TextBox27).Enabled = true;
			((Control)TextBox28).Enabled = true;
			((Control)TextBox29).Enabled = true;
			((Control)TextBox30).Enabled = true;
			((Control)TextBox31).Enabled = true;
			break;
		case 32:
			((Control)TextBox1).Enabled = true;
			((Control)TextBox2).Enabled = true;
			((Control)TextBox3).Enabled = true;
			((Control)TextBox4).Enabled = true;
			((Control)TextBox5).Enabled = true;
			((Control)TextBox6).Enabled = true;
			((Control)TextBox7).Enabled = true;
			((Control)TextBox8).Enabled = true;
			((Control)TextBox9).Enabled = true;
			((Control)TextBox10).Enabled = true;
			((Control)TextBox11).Enabled = true;
			((Control)TextBox12).Enabled = true;
			((Control)TextBox13).Enabled = true;
			((Control)TextBox14).Enabled = true;
			((Control)TextBox15).Enabled = true;
			((Control)TextBox16).Enabled = true;
			((Control)TextBox17).Enabled = true;
			((Control)TextBox18).Enabled = true;
			((Control)TextBox19).Enabled = true;
			((Control)TextBox20).Enabled = true;
			((Control)TextBox21).Enabled = true;
			((Control)TextBox22).Enabled = true;
			((Control)TextBox23).Enabled = true;
			((Control)TextBox24).Enabled = true;
			((Control)TextBox25).Enabled = true;
			((Control)TextBox26).Enabled = true;
			((Control)TextBox27).Enabled = true;
			((Control)TextBox28).Enabled = true;
			((Control)TextBox29).Enabled = true;
			((Control)TextBox30).Enabled = true;
			((Control)TextBox31).Enabled = true;
			((Control)TextBox32).Enabled = true;
			break;
		case 33:
			((Control)TextBox1).Enabled = true;
			((Control)TextBox2).Enabled = true;
			((Control)TextBox3).Enabled = true;
			((Control)TextBox4).Enabled = true;
			((Control)TextBox5).Enabled = true;
			((Control)TextBox6).Enabled = true;
			((Control)TextBox7).Enabled = true;
			((Control)TextBox8).Enabled = true;
			((Control)TextBox9).Enabled = true;
			((Control)TextBox10).Enabled = true;
			((Control)TextBox11).Enabled = true;
			((Control)TextBox12).Enabled = true;
			((Control)TextBox13).Enabled = true;
			((Control)TextBox14).Enabled = true;
			((Control)TextBox15).Enabled = true;
			((Control)TextBox16).Enabled = true;
			((Control)TextBox17).Enabled = true;
			((Control)TextBox18).Enabled = true;
			((Control)TextBox19).Enabled = true;
			((Control)TextBox20).Enabled = true;
			((Control)TextBox21).Enabled = true;
			((Control)TextBox22).Enabled = true;
			((Control)TextBox23).Enabled = true;
			((Control)TextBox24).Enabled = true;
			((Control)TextBox25).Enabled = true;
			((Control)TextBox26).Enabled = true;
			((Control)TextBox27).Enabled = true;
			((Control)TextBox28).Enabled = true;
			((Control)TextBox29).Enabled = true;
			((Control)TextBox30).Enabled = true;
			((Control)TextBox31).Enabled = true;
			((Control)TextBox32).Enabled = true;
			((Control)TextBox33).Enabled = true;
			break;
		case 34:
			((Control)TextBox1).Enabled = true;
			((Control)TextBox2).Enabled = true;
			((Control)TextBox3).Enabled = true;
			((Control)TextBox4).Enabled = true;
			((Control)TextBox5).Enabled = true;
			((Control)TextBox6).Enabled = true;
			((Control)TextBox7).Enabled = true;
			((Control)TextBox8).Enabled = true;
			((Control)TextBox9).Enabled = true;
			((Control)TextBox10).Enabled = true;
			((Control)TextBox11).Enabled = true;
			((Control)TextBox12).Enabled = true;
			((Control)TextBox13).Enabled = true;
			((Control)TextBox14).Enabled = true;
			((Control)TextBox15).Enabled = true;
			((Control)TextBox16).Enabled = true;
			((Control)TextBox17).Enabled = true;
			((Control)TextBox18).Enabled = true;
			((Control)TextBox19).Enabled = true;
			((Control)TextBox20).Enabled = true;
			((Control)TextBox21).Enabled = true;
			((Control)TextBox22).Enabled = true;
			((Control)TextBox23).Enabled = true;
			((Control)TextBox24).Enabled = true;
			((Control)TextBox25).Enabled = true;
			((Control)TextBox26).Enabled = true;
			((Control)TextBox27).Enabled = true;
			((Control)TextBox28).Enabled = true;
			((Control)TextBox29).Enabled = true;
			((Control)TextBox30).Enabled = true;
			((Control)TextBox31).Enabled = true;
			((Control)TextBox32).Enabled = true;
			((Control)TextBox33).Enabled = true;
			((Control)TextBox34).Enabled = true;
			break;
		case 35:
			((Control)TextBox1).Enabled = true;
			((Control)TextBox2).Enabled = true;
			((Control)TextBox3).Enabled = true;
			((Control)TextBox4).Enabled = true;
			((Control)TextBox5).Enabled = true;
			((Control)TextBox6).Enabled = true;
			((Control)TextBox7).Enabled = true;
			((Control)TextBox8).Enabled = true;
			((Control)TextBox9).Enabled = true;
			((Control)TextBox10).Enabled = true;
			((Control)TextBox11).Enabled = true;
			((Control)TextBox12).Enabled = true;
			((Control)TextBox13).Enabled = true;
			((Control)TextBox14).Enabled = true;
			((Control)TextBox15).Enabled = true;
			((Control)TextBox16).Enabled = true;
			((Control)TextBox17).Enabled = true;
			((Control)TextBox18).Enabled = true;
			((Control)TextBox19).Enabled = true;
			((Control)TextBox20).Enabled = true;
			((Control)TextBox21).Enabled = true;
			((Control)TextBox22).Enabled = true;
			((Control)TextBox23).Enabled = true;
			((Control)TextBox24).Enabled = true;
			((Control)TextBox25).Enabled = true;
			((Control)TextBox26).Enabled = true;
			((Control)TextBox27).Enabled = true;
			((Control)TextBox28).Enabled = true;
			((Control)TextBox29).Enabled = true;
			((Control)TextBox30).Enabled = true;
			((Control)TextBox31).Enabled = true;
			((Control)TextBox32).Enabled = true;
			((Control)TextBox33).Enabled = true;
			((Control)TextBox34).Enabled = true;
			((Control)TextBox35).Enabled = true;
			break;
		case 36:
			((Control)TextBox1).Enabled = true;
			((Control)TextBox2).Enabled = true;
			((Control)TextBox3).Enabled = true;
			((Control)TextBox4).Enabled = true;
			((Control)TextBox5).Enabled = true;
			((Control)TextBox6).Enabled = true;
			((Control)TextBox7).Enabled = true;
			((Control)TextBox8).Enabled = true;
			((Control)TextBox9).Enabled = true;
			((Control)TextBox10).Enabled = true;
			((Control)TextBox11).Enabled = true;
			((Control)TextBox12).Enabled = true;
			((Control)TextBox13).Enabled = true;
			((Control)TextBox14).Enabled = true;
			((Control)TextBox15).Enabled = true;
			((Control)TextBox16).Enabled = true;
			((Control)TextBox17).Enabled = true;
			((Control)TextBox18).Enabled = true;
			((Control)TextBox19).Enabled = true;
			((Control)TextBox20).Enabled = true;
			((Control)TextBox21).Enabled = true;
			((Control)TextBox22).Enabled = true;
			((Control)TextBox23).Enabled = true;
			((Control)TextBox24).Enabled = true;
			((Control)TextBox25).Enabled = true;
			((Control)TextBox26).Enabled = true;
			((Control)TextBox27).Enabled = true;
			((Control)TextBox28).Enabled = true;
			((Control)TextBox29).Enabled = true;
			((Control)TextBox30).Enabled = true;
			((Control)TextBox31).Enabled = true;
			((Control)TextBox32).Enabled = true;
			((Control)TextBox33).Enabled = true;
			((Control)TextBox34).Enabled = true;
			((Control)TextBox35).Enabled = true;
			((Control)TextBox36).Enabled = true;
			break;
		case 37:
			((Control)TextBox1).Enabled = true;
			((Control)TextBox2).Enabled = true;
			((Control)TextBox3).Enabled = true;
			((Control)TextBox4).Enabled = true;
			((Control)TextBox5).Enabled = true;
			((Control)TextBox6).Enabled = true;
			((Control)TextBox7).Enabled = true;
			((Control)TextBox8).Enabled = true;
			((Control)TextBox9).Enabled = true;
			((Control)TextBox10).Enabled = true;
			((Control)TextBox11).Enabled = true;
			((Control)TextBox12).Enabled = true;
			((Control)TextBox13).Enabled = true;
			((Control)TextBox14).Enabled = true;
			((Control)TextBox15).Enabled = true;
			((Control)TextBox16).Enabled = true;
			((Control)TextBox17).Enabled = true;
			((Control)TextBox18).Enabled = true;
			((Control)TextBox19).Enabled = true;
			((Control)TextBox20).Enabled = true;
			((Control)TextBox21).Enabled = true;
			((Control)TextBox22).Enabled = true;
			((Control)TextBox23).Enabled = true;
			((Control)TextBox24).Enabled = true;
			((Control)TextBox25).Enabled = true;
			((Control)TextBox26).Enabled = true;
			((Control)TextBox27).Enabled = true;
			((Control)TextBox28).Enabled = true;
			((Control)TextBox29).Enabled = true;
			((Control)TextBox30).Enabled = true;
			((Control)TextBox31).Enabled = true;
			((Control)TextBox32).Enabled = true;
			((Control)TextBox33).Enabled = true;
			((Control)TextBox34).Enabled = true;
			((Control)TextBox35).Enabled = true;
			((Control)TextBox36).Enabled = true;
			((Control)TextBox37).Enabled = true;
			break;
		case 38:
			((Control)TextBox1).Enabled = true;
			((Control)TextBox2).Enabled = true;
			((Control)TextBox3).Enabled = true;
			((Control)TextBox4).Enabled = true;
			((Control)TextBox5).Enabled = true;
			((Control)TextBox6).Enabled = true;
			((Control)TextBox7).Enabled = true;
			((Control)TextBox8).Enabled = true;
			((Control)TextBox9).Enabled = true;
			((Control)TextBox10).Enabled = true;
			((Control)TextBox11).Enabled = true;
			((Control)TextBox12).Enabled = true;
			((Control)TextBox13).Enabled = true;
			((Control)TextBox14).Enabled = true;
			((Control)TextBox15).Enabled = true;
			((Control)TextBox16).Enabled = true;
			((Control)TextBox17).Enabled = true;
			((Control)TextBox18).Enabled = true;
			((Control)TextBox19).Enabled = true;
			((Control)TextBox20).Enabled = true;
			((Control)TextBox21).Enabled = true;
			((Control)TextBox22).Enabled = true;
			((Control)TextBox23).Enabled = true;
			((Control)TextBox24).Enabled = true;
			((Control)TextBox25).Enabled = true;
			((Control)TextBox26).Enabled = true;
			((Control)TextBox27).Enabled = true;
			((Control)TextBox28).Enabled = true;
			((Control)TextBox29).Enabled = true;
			((Control)TextBox30).Enabled = true;
			((Control)TextBox31).Enabled = true;
			((Control)TextBox32).Enabled = true;
			((Control)TextBox33).Enabled = true;
			((Control)TextBox34).Enabled = true;
			((Control)TextBox35).Enabled = true;
			((Control)TextBox36).Enabled = true;
			((Control)TextBox37).Enabled = true;
			((Control)TextBox38).Enabled = true;
			break;
		case 39:
			((Control)TextBox1).Enabled = true;
			((Control)TextBox2).Enabled = true;
			((Control)TextBox3).Enabled = true;
			((Control)TextBox4).Enabled = true;
			((Control)TextBox5).Enabled = true;
			((Control)TextBox6).Enabled = true;
			((Control)TextBox7).Enabled = true;
			((Control)TextBox8).Enabled = true;
			((Control)TextBox9).Enabled = true;
			((Control)TextBox10).Enabled = true;
			((Control)TextBox11).Enabled = true;
			((Control)TextBox12).Enabled = true;
			((Control)TextBox13).Enabled = true;
			((Control)TextBox14).Enabled = true;
			((Control)TextBox15).Enabled = true;
			((Control)TextBox16).Enabled = true;
			((Control)TextBox17).Enabled = true;
			((Control)TextBox18).Enabled = true;
			((Control)TextBox19).Enabled = true;
			((Control)TextBox20).Enabled = true;
			((Control)TextBox21).Enabled = true;
			((Control)TextBox22).Enabled = true;
			((Control)TextBox23).Enabled = true;
			((Control)TextBox24).Enabled = true;
			((Control)TextBox25).Enabled = true;
			((Control)TextBox26).Enabled = true;
			((Control)TextBox27).Enabled = true;
			((Control)TextBox28).Enabled = true;
			((Control)TextBox29).Enabled = true;
			((Control)TextBox30).Enabled = true;
			((Control)TextBox31).Enabled = true;
			((Control)TextBox32).Enabled = true;
			((Control)TextBox33).Enabled = true;
			((Control)TextBox34).Enabled = true;
			((Control)TextBox35).Enabled = true;
			((Control)TextBox36).Enabled = true;
			((Control)TextBox37).Enabled = true;
			((Control)TextBox38).Enabled = true;
			((Control)TextBox39).Enabled = true;
			break;
		case 40:
			((Control)TextBox1).Enabled = true;
			((Control)TextBox2).Enabled = true;
			((Control)TextBox3).Enabled = true;
			((Control)TextBox4).Enabled = true;
			((Control)TextBox5).Enabled = true;
			((Control)TextBox6).Enabled = true;
			((Control)TextBox7).Enabled = true;
			((Control)TextBox8).Enabled = true;
			((Control)TextBox9).Enabled = true;
			((Control)TextBox10).Enabled = true;
			((Control)TextBox11).Enabled = true;
			((Control)TextBox12).Enabled = true;
			((Control)TextBox13).Enabled = true;
			((Control)TextBox14).Enabled = true;
			((Control)TextBox15).Enabled = true;
			((Control)TextBox16).Enabled = true;
			((Control)TextBox17).Enabled = true;
			((Control)TextBox18).Enabled = true;
			((Control)TextBox19).Enabled = true;
			((Control)TextBox20).Enabled = true;
			((Control)TextBox21).Enabled = true;
			((Control)TextBox22).Enabled = true;
			((Control)TextBox23).Enabled = true;
			((Control)TextBox24).Enabled = true;
			((Control)TextBox25).Enabled = true;
			((Control)TextBox26).Enabled = true;
			((Control)TextBox27).Enabled = true;
			((Control)TextBox28).Enabled = true;
			((Control)TextBox29).Enabled = true;
			((Control)TextBox30).Enabled = true;
			((Control)TextBox31).Enabled = true;
			((Control)TextBox32).Enabled = true;
			((Control)TextBox33).Enabled = true;
			((Control)TextBox34).Enabled = true;
			((Control)TextBox35).Enabled = true;
			((Control)TextBox36).Enabled = true;
			((Control)TextBox37).Enabled = true;
			((Control)TextBox38).Enabled = true;
			((Control)TextBox39).Enabled = true;
			((Control)TextBox40).Enabled = true;
			break;
		case 41:
			((Control)TextBox1).Enabled = true;
			((Control)TextBox2).Enabled = true;
			((Control)TextBox3).Enabled = true;
			((Control)TextBox4).Enabled = true;
			((Control)TextBox5).Enabled = true;
			((Control)TextBox6).Enabled = true;
			((Control)TextBox7).Enabled = true;
			((Control)TextBox8).Enabled = true;
			((Control)TextBox9).Enabled = true;
			((Control)TextBox10).Enabled = true;
			((Control)TextBox11).Enabled = true;
			((Control)TextBox12).Enabled = true;
			((Control)TextBox13).Enabled = true;
			((Control)TextBox14).Enabled = true;
			((Control)TextBox15).Enabled = true;
			((Control)TextBox16).Enabled = true;
			((Control)TextBox17).Enabled = true;
			((Control)TextBox18).Enabled = true;
			((Control)TextBox19).Enabled = true;
			((Control)TextBox20).Enabled = true;
			((Control)TextBox21).Enabled = true;
			((Control)TextBox22).Enabled = true;
			((Control)TextBox23).Enabled = true;
			((Control)TextBox24).Enabled = true;
			((Control)TextBox25).Enabled = true;
			((Control)TextBox26).Enabled = true;
			((Control)TextBox27).Enabled = true;
			((Control)TextBox28).Enabled = true;
			((Control)TextBox29).Enabled = true;
			((Control)TextBox30).Enabled = true;
			((Control)TextBox31).Enabled = true;
			((Control)TextBox32).Enabled = true;
			((Control)TextBox33).Enabled = true;
			((Control)TextBox34).Enabled = true;
			((Control)TextBox35).Enabled = true;
			((Control)TextBox36).Enabled = true;
			((Control)TextBox37).Enabled = true;
			((Control)TextBox38).Enabled = true;
			((Control)TextBox39).Enabled = true;
			((Control)TextBox40).Enabled = true;
			((Control)TextBox41).Enabled = true;
			break;
		case 42:
			((Control)TextBox1).Enabled = true;
			((Control)TextBox2).Enabled = true;
			((Control)TextBox3).Enabled = true;
			((Control)TextBox4).Enabled = true;
			((Control)TextBox5).Enabled = true;
			((Control)TextBox6).Enabled = true;
			((Control)TextBox7).Enabled = true;
			((Control)TextBox8).Enabled = true;
			((Control)TextBox9).Enabled = true;
			((Control)TextBox10).Enabled = true;
			((Control)TextBox11).Enabled = true;
			((Control)TextBox12).Enabled = true;
			((Control)TextBox13).Enabled = true;
			((Control)TextBox14).Enabled = true;
			((Control)TextBox15).Enabled = true;
			((Control)TextBox16).Enabled = true;
			((Control)TextBox17).Enabled = true;
			((Control)TextBox18).Enabled = true;
			((Control)TextBox19).Enabled = true;
			((Control)TextBox20).Enabled = true;
			((Control)TextBox21).Enabled = true;
			((Control)TextBox22).Enabled = true;
			((Control)TextBox23).Enabled = true;
			((Control)TextBox24).Enabled = true;
			((Control)TextBox25).Enabled = true;
			((Control)TextBox26).Enabled = true;
			((Control)TextBox27).Enabled = true;
			((Control)TextBox28).Enabled = true;
			((Control)TextBox29).Enabled = true;
			((Control)TextBox30).Enabled = true;
			((Control)TextBox31).Enabled = true;
			((Control)TextBox32).Enabled = true;
			((Control)TextBox33).Enabled = true;
			((Control)TextBox34).Enabled = true;
			((Control)TextBox35).Enabled = true;
			((Control)TextBox36).Enabled = true;
			((Control)TextBox37).Enabled = true;
			((Control)TextBox38).Enabled = true;
			((Control)TextBox39).Enabled = true;
			((Control)TextBox40).Enabled = true;
			((Control)TextBox41).Enabled = true;
			((Control)TextBox42).Enabled = true;
			break;
		case 43:
			((Control)TextBox1).Enabled = true;
			((Control)TextBox2).Enabled = true;
			((Control)TextBox3).Enabled = true;
			((Control)TextBox4).Enabled = true;
			((Control)TextBox5).Enabled = true;
			((Control)TextBox6).Enabled = true;
			((Control)TextBox7).Enabled = true;
			((Control)TextBox8).Enabled = true;
			((Control)TextBox9).Enabled = true;
			((Control)TextBox10).Enabled = true;
			((Control)TextBox11).Enabled = true;
			((Control)TextBox12).Enabled = true;
			((Control)TextBox13).Enabled = true;
			((Control)TextBox14).Enabled = true;
			((Control)TextBox15).Enabled = true;
			((Control)TextBox16).Enabled = true;
			((Control)TextBox17).Enabled = true;
			((Control)TextBox18).Enabled = true;
			((Control)TextBox19).Enabled = true;
			((Control)TextBox20).Enabled = true;
			((Control)TextBox21).Enabled = true;
			((Control)TextBox22).Enabled = true;
			((Control)TextBox23).Enabled = true;
			((Control)TextBox24).Enabled = true;
			((Control)TextBox25).Enabled = true;
			((Control)TextBox26).Enabled = true;
			((Control)TextBox27).Enabled = true;
			((Control)TextBox28).Enabled = true;
			((Control)TextBox29).Enabled = true;
			((Control)TextBox30).Enabled = true;
			((Control)TextBox31).Enabled = true;
			((Control)TextBox32).Enabled = true;
			((Control)TextBox33).Enabled = true;
			((Control)TextBox34).Enabled = true;
			((Control)TextBox35).Enabled = true;
			((Control)TextBox36).Enabled = true;
			((Control)TextBox37).Enabled = true;
			((Control)TextBox38).Enabled = true;
			((Control)TextBox39).Enabled = true;
			((Control)TextBox40).Enabled = true;
			((Control)TextBox41).Enabled = true;
			((Control)TextBox42).Enabled = true;
			((Control)TextBox43).Enabled = true;
			break;
		case 44:
			((Control)TextBox1).Enabled = true;
			((Control)TextBox2).Enabled = true;
			((Control)TextBox3).Enabled = true;
			((Control)TextBox4).Enabled = true;
			((Control)TextBox5).Enabled = true;
			((Control)TextBox6).Enabled = true;
			((Control)TextBox7).Enabled = true;
			((Control)TextBox8).Enabled = true;
			((Control)TextBox9).Enabled = true;
			((Control)TextBox10).Enabled = true;
			((Control)TextBox11).Enabled = true;
			((Control)TextBox12).Enabled = true;
			((Control)TextBox13).Enabled = true;
			((Control)TextBox14).Enabled = true;
			((Control)TextBox15).Enabled = true;
			((Control)TextBox16).Enabled = true;
			((Control)TextBox17).Enabled = true;
			((Control)TextBox18).Enabled = true;
			((Control)TextBox19).Enabled = true;
			((Control)TextBox20).Enabled = true;
			((Control)TextBox21).Enabled = true;
			((Control)TextBox22).Enabled = true;
			((Control)TextBox23).Enabled = true;
			((Control)TextBox24).Enabled = true;
			((Control)TextBox25).Enabled = true;
			((Control)TextBox26).Enabled = true;
			((Control)TextBox27).Enabled = true;
			((Control)TextBox28).Enabled = true;
			((Control)TextBox29).Enabled = true;
			((Control)TextBox30).Enabled = true;
			((Control)TextBox31).Enabled = true;
			((Control)TextBox32).Enabled = true;
			((Control)TextBox33).Enabled = true;
			((Control)TextBox34).Enabled = true;
			((Control)TextBox35).Enabled = true;
			((Control)TextBox36).Enabled = true;
			((Control)TextBox37).Enabled = true;
			((Control)TextBox38).Enabled = true;
			((Control)TextBox39).Enabled = true;
			((Control)TextBox40).Enabled = true;
			((Control)TextBox41).Enabled = true;
			((Control)TextBox42).Enabled = true;
			((Control)TextBox43).Enabled = true;
			((Control)TextBox44).Enabled = true;
			break;
		case 45:
			((Control)TextBox1).Enabled = true;
			((Control)TextBox2).Enabled = true;
			((Control)TextBox3).Enabled = true;
			((Control)TextBox4).Enabled = true;
			((Control)TextBox5).Enabled = true;
			((Control)TextBox6).Enabled = true;
			((Control)TextBox7).Enabled = true;
			((Control)TextBox8).Enabled = true;
			((Control)TextBox9).Enabled = true;
			((Control)TextBox10).Enabled = true;
			((Control)TextBox11).Enabled = true;
			((Control)TextBox12).Enabled = true;
			((Control)TextBox13).Enabled = true;
			((Control)TextBox14).Enabled = true;
			((Control)TextBox15).Enabled = true;
			((Control)TextBox16).Enabled = true;
			((Control)TextBox17).Enabled = true;
			((Control)TextBox18).Enabled = true;
			((Control)TextBox19).Enabled = true;
			((Control)TextBox20).Enabled = true;
			((Control)TextBox21).Enabled = true;
			((Control)TextBox22).Enabled = true;
			((Control)TextBox23).Enabled = true;
			((Control)TextBox24).Enabled = true;
			((Control)TextBox25).Enabled = true;
			((Control)TextBox26).Enabled = true;
			((Control)TextBox27).Enabled = true;
			((Control)TextBox28).Enabled = true;
			((Control)TextBox29).Enabled = true;
			((Control)TextBox30).Enabled = true;
			((Control)TextBox31).Enabled = true;
			((Control)TextBox32).Enabled = true;
			((Control)TextBox33).Enabled = true;
			((Control)TextBox34).Enabled = true;
			((Control)TextBox35).Enabled = true;
			((Control)TextBox36).Enabled = true;
			((Control)TextBox37).Enabled = true;
			((Control)TextBox38).Enabled = true;
			((Control)TextBox39).Enabled = true;
			((Control)TextBox40).Enabled = true;
			((Control)TextBox41).Enabled = true;
			((Control)TextBox42).Enabled = true;
			((Control)TextBox43).Enabled = true;
			((Control)TextBox44).Enabled = true;
			((Control)TextBox45).Enabled = true;
			break;
		case 46:
			((Control)TextBox1).Enabled = true;
			((Control)TextBox2).Enabled = true;
			((Control)TextBox3).Enabled = true;
			((Control)TextBox4).Enabled = true;
			((Control)TextBox5).Enabled = true;
			((Control)TextBox6).Enabled = true;
			((Control)TextBox7).Enabled = true;
			((Control)TextBox8).Enabled = true;
			((Control)TextBox9).Enabled = true;
			((Control)TextBox10).Enabled = true;
			((Control)TextBox11).Enabled = true;
			((Control)TextBox12).Enabled = true;
			((Control)TextBox13).Enabled = true;
			((Control)TextBox14).Enabled = true;
			((Control)TextBox15).Enabled = true;
			((Control)TextBox16).Enabled = true;
			((Control)TextBox17).Enabled = true;
			((Control)TextBox18).Enabled = true;
			((Control)TextBox19).Enabled = true;
			((Control)TextBox20).Enabled = true;
			((Control)TextBox21).Enabled = true;
			((Control)TextBox22).Enabled = true;
			((Control)TextBox23).Enabled = true;
			((Control)TextBox24).Enabled = true;
			((Control)TextBox25).Enabled = true;
			((Control)TextBox26).Enabled = true;
			((Control)TextBox27).Enabled = true;
			((Control)TextBox28).Enabled = true;
			((Control)TextBox29).Enabled = true;
			((Control)TextBox30).Enabled = true;
			((Control)TextBox31).Enabled = true;
			((Control)TextBox32).Enabled = true;
			((Control)TextBox33).Enabled = true;
			((Control)TextBox34).Enabled = true;
			((Control)TextBox35).Enabled = true;
			((Control)TextBox36).Enabled = true;
			((Control)TextBox37).Enabled = true;
			((Control)TextBox38).Enabled = true;
			((Control)TextBox39).Enabled = true;
			((Control)TextBox40).Enabled = true;
			((Control)TextBox41).Enabled = true;
			((Control)TextBox42).Enabled = true;
			((Control)TextBox43).Enabled = true;
			((Control)TextBox44).Enabled = true;
			((Control)TextBox45).Enabled = true;
			((Control)TextBox46).Enabled = true;
			break;
		case 47:
			((Control)TextBox1).Enabled = true;
			((Control)TextBox2).Enabled = true;
			((Control)TextBox3).Enabled = true;
			((Control)TextBox4).Enabled = true;
			((Control)TextBox5).Enabled = true;
			((Control)TextBox6).Enabled = true;
			((Control)TextBox7).Enabled = true;
			((Control)TextBox8).Enabled = true;
			((Control)TextBox9).Enabled = true;
			((Control)TextBox10).Enabled = true;
			((Control)TextBox11).Enabled = true;
			((Control)TextBox12).Enabled = true;
			((Control)TextBox13).Enabled = true;
			((Control)TextBox14).Enabled = true;
			((Control)TextBox15).Enabled = true;
			((Control)TextBox16).Enabled = true;
			((Control)TextBox17).Enabled = true;
			((Control)TextBox18).Enabled = true;
			((Control)TextBox19).Enabled = true;
			((Control)TextBox20).Enabled = true;
			((Control)TextBox21).Enabled = true;
			((Control)TextBox22).Enabled = true;
			((Control)TextBox23).Enabled = true;
			((Control)TextBox24).Enabled = true;
			((Control)TextBox25).Enabled = true;
			((Control)TextBox26).Enabled = true;
			((Control)TextBox27).Enabled = true;
			((Control)TextBox28).Enabled = true;
			((Control)TextBox29).Enabled = true;
			((Control)TextBox30).Enabled = true;
			((Control)TextBox31).Enabled = true;
			((Control)TextBox32).Enabled = true;
			((Control)TextBox33).Enabled = true;
			((Control)TextBox34).Enabled = true;
			((Control)TextBox35).Enabled = true;
			((Control)TextBox36).Enabled = true;
			((Control)TextBox37).Enabled = true;
			((Control)TextBox38).Enabled = true;
			((Control)TextBox39).Enabled = true;
			((Control)TextBox40).Enabled = true;
			((Control)TextBox41).Enabled = true;
			((Control)TextBox42).Enabled = true;
			((Control)TextBox43).Enabled = true;
			((Control)TextBox44).Enabled = true;
			((Control)TextBox45).Enabled = true;
			((Control)TextBox46).Enabled = true;
			((Control)TextBox47).Enabled = true;
			break;
		case 48:
			((Control)TextBox1).Enabled = true;
			((Control)TextBox2).Enabled = true;
			((Control)TextBox3).Enabled = true;
			((Control)TextBox4).Enabled = true;
			((Control)TextBox5).Enabled = true;
			((Control)TextBox6).Enabled = true;
			((Control)TextBox7).Enabled = true;
			((Control)TextBox8).Enabled = true;
			((Control)TextBox9).Enabled = true;
			((Control)TextBox10).Enabled = true;
			((Control)TextBox11).Enabled = true;
			((Control)TextBox12).Enabled = true;
			((Control)TextBox13).Enabled = true;
			((Control)TextBox14).Enabled = true;
			((Control)TextBox15).Enabled = true;
			((Control)TextBox16).Enabled = true;
			((Control)TextBox17).Enabled = true;
			((Control)TextBox18).Enabled = true;
			((Control)TextBox19).Enabled = true;
			((Control)TextBox20).Enabled = true;
			((Control)TextBox21).Enabled = true;
			((Control)TextBox22).Enabled = true;
			((Control)TextBox23).Enabled = true;
			((Control)TextBox24).Enabled = true;
			((Control)TextBox25).Enabled = true;
			((Control)TextBox26).Enabled = true;
			((Control)TextBox27).Enabled = true;
			((Control)TextBox28).Enabled = true;
			((Control)TextBox29).Enabled = true;
			((Control)TextBox30).Enabled = true;
			((Control)TextBox31).Enabled = true;
			((Control)TextBox32).Enabled = true;
			((Control)TextBox33).Enabled = true;
			((Control)TextBox34).Enabled = true;
			((Control)TextBox35).Enabled = true;
			((Control)TextBox36).Enabled = true;
			((Control)TextBox37).Enabled = true;
			((Control)TextBox38).Enabled = true;
			((Control)TextBox39).Enabled = true;
			((Control)TextBox40).Enabled = true;
			((Control)TextBox41).Enabled = true;
			((Control)TextBox42).Enabled = true;
			((Control)TextBox43).Enabled = true;
			((Control)TextBox44).Enabled = true;
			((Control)TextBox45).Enabled = true;
			((Control)TextBox46).Enabled = true;
			((Control)TextBox47).Enabled = true;
			((Control)TextBox48).Enabled = true;
			break;
		case 49:
			((Control)TextBox1).Enabled = true;
			((Control)TextBox2).Enabled = true;
			((Control)TextBox3).Enabled = true;
			((Control)TextBox4).Enabled = true;
			((Control)TextBox5).Enabled = true;
			((Control)TextBox6).Enabled = true;
			((Control)TextBox7).Enabled = true;
			((Control)TextBox8).Enabled = true;
			((Control)TextBox9).Enabled = true;
			((Control)TextBox10).Enabled = true;
			((Control)TextBox11).Enabled = true;
			((Control)TextBox12).Enabled = true;
			((Control)TextBox13).Enabled = true;
			((Control)TextBox14).Enabled = true;
			((Control)TextBox15).Enabled = true;
			((Control)TextBox16).Enabled = true;
			((Control)TextBox17).Enabled = true;
			((Control)TextBox18).Enabled = true;
			((Control)TextBox19).Enabled = true;
			((Control)TextBox20).Enabled = true;
			((Control)TextBox21).Enabled = true;
			((Control)TextBox22).Enabled = true;
			((Control)TextBox23).Enabled = true;
			((Control)TextBox24).Enabled = true;
			((Control)TextBox25).Enabled = true;
			((Control)TextBox26).Enabled = true;
			((Control)TextBox27).Enabled = true;
			((Control)TextBox28).Enabled = true;
			((Control)TextBox29).Enabled = true;
			((Control)TextBox30).Enabled = true;
			((Control)TextBox31).Enabled = true;
			((Control)TextBox32).Enabled = true;
			((Control)TextBox33).Enabled = true;
			((Control)TextBox34).Enabled = true;
			((Control)TextBox35).Enabled = true;
			((Control)TextBox36).Enabled = true;
			((Control)TextBox37).Enabled = true;
			((Control)TextBox38).Enabled = true;
			((Control)TextBox39).Enabled = true;
			((Control)TextBox40).Enabled = true;
			((Control)TextBox41).Enabled = true;
			((Control)TextBox42).Enabled = true;
			((Control)TextBox43).Enabled = true;
			((Control)TextBox44).Enabled = true;
			((Control)TextBox45).Enabled = true;
			((Control)TextBox46).Enabled = true;
			((Control)TextBox47).Enabled = true;
			((Control)TextBox48).Enabled = true;
			((Control)TextBox49).Enabled = true;
			break;
		case 50:
			((Control)TextBox1).Enabled = true;
			((Control)TextBox2).Enabled = true;
			((Control)TextBox3).Enabled = true;
			((Control)TextBox4).Enabled = true;
			((Control)TextBox5).Enabled = true;
			((Control)TextBox6).Enabled = true;
			((Control)TextBox7).Enabled = true;
			((Control)TextBox8).Enabled = true;
			((Control)TextBox9).Enabled = true;
			((Control)TextBox10).Enabled = true;
			((Control)TextBox11).Enabled = true;
			((Control)TextBox12).Enabled = true;
			((Control)TextBox13).Enabled = true;
			((Control)TextBox14).Enabled = true;
			((Control)TextBox15).Enabled = true;
			((Control)TextBox16).Enabled = true;
			((Control)TextBox17).Enabled = true;
			((Control)TextBox18).Enabled = true;
			((Control)TextBox19).Enabled = true;
			((Control)TextBox20).Enabled = true;
			((Control)TextBox21).Enabled = true;
			((Control)TextBox22).Enabled = true;
			((Control)TextBox23).Enabled = true;
			((Control)TextBox24).Enabled = true;
			((Control)TextBox25).Enabled = true;
			((Control)TextBox26).Enabled = true;
			((Control)TextBox27).Enabled = true;
			((Control)TextBox28).Enabled = true;
			((Control)TextBox29).Enabled = true;
			((Control)TextBox30).Enabled = true;
			((Control)TextBox31).Enabled = true;
			((Control)TextBox32).Enabled = true;
			((Control)TextBox33).Enabled = true;
			((Control)TextBox34).Enabled = true;
			((Control)TextBox35).Enabled = true;
			((Control)TextBox36).Enabled = true;
			((Control)TextBox37).Enabled = true;
			((Control)TextBox38).Enabled = true;
			((Control)TextBox39).Enabled = true;
			((Control)TextBox40).Enabled = true;
			((Control)TextBox41).Enabled = true;
			((Control)TextBox42).Enabled = true;
			((Control)TextBox43).Enabled = true;
			((Control)TextBox44).Enabled = true;
			((Control)TextBox45).Enabled = true;
			((Control)TextBox46).Enabled = true;
			((Control)TextBox47).Enabled = true;
			((Control)TextBox48).Enabled = true;
			((Control)TextBox49).Enabled = true;
			((Control)TextBox50).Enabled = true;
			break;
		case 51:
			((Control)TextBox1).Enabled = true;
			((Control)TextBox2).Enabled = true;
			((Control)TextBox3).Enabled = true;
			((Control)TextBox4).Enabled = true;
			((Control)TextBox5).Enabled = true;
			((Control)TextBox6).Enabled = true;
			((Control)TextBox7).Enabled = true;
			((Control)TextBox8).Enabled = true;
			((Control)TextBox9).Enabled = true;
			((Control)TextBox10).Enabled = true;
			((Control)TextBox11).Enabled = true;
			((Control)TextBox12).Enabled = true;
			((Control)TextBox13).Enabled = true;
			((Control)TextBox14).Enabled = true;
			((Control)TextBox15).Enabled = true;
			((Control)TextBox16).Enabled = true;
			((Control)TextBox17).Enabled = true;
			((Control)TextBox18).Enabled = true;
			((Control)TextBox19).Enabled = true;
			((Control)TextBox20).Enabled = true;
			((Control)TextBox21).Enabled = true;
			((Control)TextBox22).Enabled = true;
			((Control)TextBox23).Enabled = true;
			((Control)TextBox24).Enabled = true;
			((Control)TextBox25).Enabled = true;
			((Control)TextBox26).Enabled = true;
			((Control)TextBox27).Enabled = true;
			((Control)TextBox28).Enabled = true;
			((Control)TextBox29).Enabled = true;
			((Control)TextBox30).Enabled = true;
			((Control)TextBox31).Enabled = true;
			((Control)TextBox32).Enabled = true;
			((Control)TextBox33).Enabled = true;
			((Control)TextBox34).Enabled = true;
			((Control)TextBox35).Enabled = true;
			((Control)TextBox36).Enabled = true;
			((Control)TextBox37).Enabled = true;
			((Control)TextBox38).Enabled = true;
			((Control)TextBox39).Enabled = true;
			((Control)TextBox40).Enabled = true;
			((Control)TextBox41).Enabled = true;
			((Control)TextBox42).Enabled = true;
			((Control)TextBox43).Enabled = true;
			((Control)TextBox44).Enabled = true;
			((Control)TextBox45).Enabled = true;
			((Control)TextBox46).Enabled = true;
			((Control)TextBox47).Enabled = true;
			((Control)TextBox48).Enabled = true;
			((Control)TextBox49).Enabled = true;
			((Control)TextBox50).Enabled = true;
			((Control)TextBox51).Enabled = true;
			break;
		case 52:
			((Control)TextBox1).Enabled = true;
			((Control)TextBox2).Enabled = true;
			((Control)TextBox3).Enabled = true;
			((Control)TextBox4).Enabled = true;
			((Control)TextBox5).Enabled = true;
			((Control)TextBox6).Enabled = true;
			((Control)TextBox7).Enabled = true;
			((Control)TextBox8).Enabled = true;
			((Control)TextBox9).Enabled = true;
			((Control)TextBox10).Enabled = true;
			((Control)TextBox11).Enabled = true;
			((Control)TextBox12).Enabled = true;
			((Control)TextBox13).Enabled = true;
			((Control)TextBox14).Enabled = true;
			((Control)TextBox15).Enabled = true;
			((Control)TextBox16).Enabled = true;
			((Control)TextBox17).Enabled = true;
			((Control)TextBox18).Enabled = true;
			((Control)TextBox19).Enabled = true;
			((Control)TextBox20).Enabled = true;
			((Control)TextBox21).Enabled = true;
			((Control)TextBox22).Enabled = true;
			((Control)TextBox23).Enabled = true;
			((Control)TextBox24).Enabled = true;
			((Control)TextBox25).Enabled = true;
			((Control)TextBox26).Enabled = true;
			((Control)TextBox27).Enabled = true;
			((Control)TextBox28).Enabled = true;
			((Control)TextBox29).Enabled = true;
			((Control)TextBox30).Enabled = true;
			((Control)TextBox31).Enabled = true;
			((Control)TextBox32).Enabled = true;
			((Control)TextBox33).Enabled = true;
			((Control)TextBox34).Enabled = true;
			((Control)TextBox35).Enabled = true;
			((Control)TextBox36).Enabled = true;
			((Control)TextBox37).Enabled = true;
			((Control)TextBox38).Enabled = true;
			((Control)TextBox39).Enabled = true;
			((Control)TextBox40).Enabled = true;
			((Control)TextBox41).Enabled = true;
			((Control)TextBox42).Enabled = true;
			((Control)TextBox43).Enabled = true;
			((Control)TextBox44).Enabled = true;
			((Control)TextBox45).Enabled = true;
			((Control)TextBox46).Enabled = true;
			((Control)TextBox47).Enabled = true;
			((Control)TextBox48).Enabled = true;
			((Control)TextBox49).Enabled = true;
			((Control)TextBox50).Enabled = true;
			((Control)TextBox51).Enabled = true;
			((Control)TextBox52).Enabled = true;
			break;
		case 53:
			((Control)TextBox1).Enabled = true;
			((Control)TextBox2).Enabled = true;
			((Control)TextBox3).Enabled = true;
			((Control)TextBox4).Enabled = true;
			((Control)TextBox5).Enabled = true;
			((Control)TextBox6).Enabled = true;
			((Control)TextBox7).Enabled = true;
			((Control)TextBox8).Enabled = true;
			((Control)TextBox9).Enabled = true;
			((Control)TextBox10).Enabled = true;
			((Control)TextBox11).Enabled = true;
			((Control)TextBox12).Enabled = true;
			((Control)TextBox13).Enabled = true;
			((Control)TextBox14).Enabled = true;
			((Control)TextBox15).Enabled = true;
			((Control)TextBox16).Enabled = true;
			((Control)TextBox17).Enabled = true;
			((Control)TextBox18).Enabled = true;
			((Control)TextBox19).Enabled = true;
			((Control)TextBox20).Enabled = true;
			((Control)TextBox21).Enabled = true;
			((Control)TextBox22).Enabled = true;
			((Control)TextBox23).Enabled = true;
			((Control)TextBox24).Enabled = true;
			((Control)TextBox25).Enabled = true;
			((Control)TextBox26).Enabled = true;
			((Control)TextBox27).Enabled = true;
			((Control)TextBox28).Enabled = true;
			((Control)TextBox29).Enabled = true;
			((Control)TextBox30).Enabled = true;
			((Control)TextBox31).Enabled = true;
			((Control)TextBox32).Enabled = true;
			((Control)TextBox33).Enabled = true;
			((Control)TextBox34).Enabled = true;
			((Control)TextBox35).Enabled = true;
			((Control)TextBox36).Enabled = true;
			((Control)TextBox37).Enabled = true;
			((Control)TextBox38).Enabled = true;
			((Control)TextBox39).Enabled = true;
			((Control)TextBox40).Enabled = true;
			((Control)TextBox41).Enabled = true;
			((Control)TextBox42).Enabled = true;
			((Control)TextBox43).Enabled = true;
			((Control)TextBox44).Enabled = true;
			((Control)TextBox45).Enabled = true;
			((Control)TextBox46).Enabled = true;
			((Control)TextBox47).Enabled = true;
			((Control)TextBox48).Enabled = true;
			((Control)TextBox49).Enabled = true;
			((Control)TextBox50).Enabled = true;
			((Control)TextBox51).Enabled = true;
			((Control)TextBox52).Enabled = true;
			((Control)TextBox53).Enabled = true;
			break;
		case 54:
			((Control)TextBox1).Enabled = true;
			((Control)TextBox2).Enabled = true;
			((Control)TextBox3).Enabled = true;
			((Control)TextBox4).Enabled = true;
			((Control)TextBox5).Enabled = true;
			((Control)TextBox6).Enabled = true;
			((Control)TextBox7).Enabled = true;
			((Control)TextBox8).Enabled = true;
			((Control)TextBox9).Enabled = true;
			((Control)TextBox10).Enabled = true;
			((Control)TextBox11).Enabled = true;
			((Control)TextBox12).Enabled = true;
			((Control)TextBox13).Enabled = true;
			((Control)TextBox14).Enabled = true;
			((Control)TextBox15).Enabled = true;
			((Control)TextBox16).Enabled = true;
			((Control)TextBox17).Enabled = true;
			((Control)TextBox18).Enabled = true;
			((Control)TextBox19).Enabled = true;
			((Control)TextBox20).Enabled = true;
			((Control)TextBox21).Enabled = true;
			((Control)TextBox22).Enabled = true;
			((Control)TextBox23).Enabled = true;
			((Control)TextBox24).Enabled = true;
			((Control)TextBox25).Enabled = true;
			((Control)TextBox26).Enabled = true;
			((Control)TextBox27).Enabled = true;
			((Control)TextBox28).Enabled = true;
			((Control)TextBox29).Enabled = true;
			((Control)TextBox30).Enabled = true;
			((Control)TextBox31).Enabled = true;
			((Control)TextBox32).Enabled = true;
			((Control)TextBox33).Enabled = true;
			((Control)TextBox34).Enabled = true;
			((Control)TextBox35).Enabled = true;
			((Control)TextBox36).Enabled = true;
			((Control)TextBox37).Enabled = true;
			((Control)TextBox38).Enabled = true;
			((Control)TextBox39).Enabled = true;
			((Control)TextBox40).Enabled = true;
			((Control)TextBox41).Enabled = true;
			((Control)TextBox42).Enabled = true;
			((Control)TextBox43).Enabled = true;
			((Control)TextBox44).Enabled = true;
			((Control)TextBox45).Enabled = true;
			((Control)TextBox46).Enabled = true;
			((Control)TextBox47).Enabled = true;
			((Control)TextBox48).Enabled = true;
			((Control)TextBox49).Enabled = true;
			((Control)TextBox50).Enabled = true;
			((Control)TextBox51).Enabled = true;
			((Control)TextBox52).Enabled = true;
			((Control)TextBox53).Enabled = true;
			((Control)TextBox54).Enabled = true;
			break;
		case 55:
			((Control)TextBox1).Enabled = true;
			((Control)TextBox2).Enabled = true;
			((Control)TextBox3).Enabled = true;
			((Control)TextBox4).Enabled = true;
			((Control)TextBox5).Enabled = true;
			((Control)TextBox6).Enabled = true;
			((Control)TextBox7).Enabled = true;
			((Control)TextBox8).Enabled = true;
			((Control)TextBox9).Enabled = true;
			((Control)TextBox10).Enabled = true;
			((Control)TextBox11).Enabled = true;
			((Control)TextBox12).Enabled = true;
			((Control)TextBox13).Enabled = true;
			((Control)TextBox14).Enabled = true;
			((Control)TextBox15).Enabled = true;
			((Control)TextBox16).Enabled = true;
			((Control)TextBox17).Enabled = true;
			((Control)TextBox18).Enabled = true;
			((Control)TextBox19).Enabled = true;
			((Control)TextBox20).Enabled = true;
			((Control)TextBox21).Enabled = true;
			((Control)TextBox22).Enabled = true;
			((Control)TextBox23).Enabled = true;
			((Control)TextBox24).Enabled = true;
			((Control)TextBox25).Enabled = true;
			((Control)TextBox26).Enabled = true;
			((Control)TextBox27).Enabled = true;
			((Control)TextBox28).Enabled = true;
			((Control)TextBox29).Enabled = true;
			((Control)TextBox30).Enabled = true;
			((Control)TextBox31).Enabled = true;
			((Control)TextBox32).Enabled = true;
			((Control)TextBox33).Enabled = true;
			((Control)TextBox34).Enabled = true;
			((Control)TextBox35).Enabled = true;
			((Control)TextBox36).Enabled = true;
			((Control)TextBox37).Enabled = true;
			((Control)TextBox38).Enabled = true;
			((Control)TextBox39).Enabled = true;
			((Control)TextBox40).Enabled = true;
			((Control)TextBox41).Enabled = true;
			((Control)TextBox42).Enabled = true;
			((Control)TextBox43).Enabled = true;
			((Control)TextBox44).Enabled = true;
			((Control)TextBox45).Enabled = true;
			((Control)TextBox46).Enabled = true;
			((Control)TextBox47).Enabled = true;
			((Control)TextBox48).Enabled = true;
			((Control)TextBox49).Enabled = true;
			((Control)TextBox50).Enabled = true;
			((Control)TextBox51).Enabled = true;
			((Control)TextBox52).Enabled = true;
			((Control)TextBox53).Enabled = true;
			((Control)TextBox54).Enabled = true;
			((Control)TextBox55).Enabled = true;
			break;
		case 56:
			((Control)TextBox1).Enabled = true;
			((Control)TextBox2).Enabled = true;
			((Control)TextBox3).Enabled = true;
			((Control)TextBox4).Enabled = true;
			((Control)TextBox5).Enabled = true;
			((Control)TextBox6).Enabled = true;
			((Control)TextBox7).Enabled = true;
			((Control)TextBox8).Enabled = true;
			((Control)TextBox9).Enabled = true;
			((Control)TextBox10).Enabled = true;
			((Control)TextBox11).Enabled = true;
			((Control)TextBox12).Enabled = true;
			((Control)TextBox13).Enabled = true;
			((Control)TextBox14).Enabled = true;
			((Control)TextBox15).Enabled = true;
			((Control)TextBox16).Enabled = true;
			((Control)TextBox17).Enabled = true;
			((Control)TextBox18).Enabled = true;
			((Control)TextBox19).Enabled = true;
			((Control)TextBox20).Enabled = true;
			((Control)TextBox21).Enabled = true;
			((Control)TextBox22).Enabled = true;
			((Control)TextBox23).Enabled = true;
			((Control)TextBox24).Enabled = true;
			((Control)TextBox25).Enabled = true;
			((Control)TextBox26).Enabled = true;
			((Control)TextBox27).Enabled = true;
			((Control)TextBox28).Enabled = true;
			((Control)TextBox29).Enabled = true;
			((Control)TextBox30).Enabled = true;
			((Control)TextBox31).Enabled = true;
			((Control)TextBox32).Enabled = true;
			((Control)TextBox33).Enabled = true;
			((Control)TextBox34).Enabled = true;
			((Control)TextBox35).Enabled = true;
			((Control)TextBox36).Enabled = true;
			((Control)TextBox37).Enabled = true;
			((Control)TextBox38).Enabled = true;
			((Control)TextBox39).Enabled = true;
			((Control)TextBox40).Enabled = true;
			((Control)TextBox41).Enabled = true;
			((Control)TextBox42).Enabled = true;
			((Control)TextBox43).Enabled = true;
			((Control)TextBox44).Enabled = true;
			((Control)TextBox45).Enabled = true;
			((Control)TextBox46).Enabled = true;
			((Control)TextBox47).Enabled = true;
			((Control)TextBox48).Enabled = true;
			((Control)TextBox49).Enabled = true;
			((Control)TextBox50).Enabled = true;
			((Control)TextBox51).Enabled = true;
			((Control)TextBox52).Enabled = true;
			((Control)TextBox53).Enabled = true;
			((Control)TextBox54).Enabled = true;
			((Control)TextBox55).Enabled = true;
			((Control)TextBox56).Enabled = true;
			break;
		case 57:
			((Control)TextBox1).Enabled = true;
			((Control)TextBox2).Enabled = true;
			((Control)TextBox3).Enabled = true;
			((Control)TextBox4).Enabled = true;
			((Control)TextBox5).Enabled = true;
			((Control)TextBox6).Enabled = true;
			((Control)TextBox7).Enabled = true;
			((Control)TextBox8).Enabled = true;
			((Control)TextBox9).Enabled = true;
			((Control)TextBox10).Enabled = true;
			((Control)TextBox11).Enabled = true;
			((Control)TextBox12).Enabled = true;
			((Control)TextBox13).Enabled = true;
			((Control)TextBox14).Enabled = true;
			((Control)TextBox15).Enabled = true;
			((Control)TextBox16).Enabled = true;
			((Control)TextBox17).Enabled = true;
			((Control)TextBox18).Enabled = true;
			((Control)TextBox19).Enabled = true;
			((Control)TextBox20).Enabled = true;
			((Control)TextBox21).Enabled = true;
			((Control)TextBox22).Enabled = true;
			((Control)TextBox23).Enabled = true;
			((Control)TextBox24).Enabled = true;
			((Control)TextBox25).Enabled = true;
			((Control)TextBox26).Enabled = true;
			((Control)TextBox27).Enabled = true;
			((Control)TextBox28).Enabled = true;
			((Control)TextBox29).Enabled = true;
			((Control)TextBox30).Enabled = true;
			((Control)TextBox31).Enabled = true;
			((Control)TextBox32).Enabled = true;
			((Control)TextBox33).Enabled = true;
			((Control)TextBox34).Enabled = true;
			((Control)TextBox35).Enabled = true;
			((Control)TextBox36).Enabled = true;
			((Control)TextBox37).Enabled = true;
			((Control)TextBox38).Enabled = true;
			((Control)TextBox39).Enabled = true;
			((Control)TextBox40).Enabled = true;
			((Control)TextBox41).Enabled = true;
			((Control)TextBox42).Enabled = true;
			((Control)TextBox43).Enabled = true;
			((Control)TextBox44).Enabled = true;
			((Control)TextBox45).Enabled = true;
			((Control)TextBox46).Enabled = true;
			((Control)TextBox47).Enabled = true;
			((Control)TextBox48).Enabled = true;
			((Control)TextBox49).Enabled = true;
			((Control)TextBox50).Enabled = true;
			((Control)TextBox51).Enabled = true;
			((Control)TextBox52).Enabled = true;
			((Control)TextBox53).Enabled = true;
			((Control)TextBox54).Enabled = true;
			((Control)TextBox55).Enabled = true;
			((Control)TextBox56).Enabled = true;
			((Control)TextBox57).Enabled = true;
			break;
		case 58:
			((Control)TextBox1).Enabled = true;
			((Control)TextBox2).Enabled = true;
			((Control)TextBox3).Enabled = true;
			((Control)TextBox4).Enabled = true;
			((Control)TextBox5).Enabled = true;
			((Control)TextBox6).Enabled = true;
			((Control)TextBox7).Enabled = true;
			((Control)TextBox8).Enabled = true;
			((Control)TextBox9).Enabled = true;
			((Control)TextBox10).Enabled = true;
			((Control)TextBox11).Enabled = true;
			((Control)TextBox12).Enabled = true;
			((Control)TextBox13).Enabled = true;
			((Control)TextBox14).Enabled = true;
			((Control)TextBox15).Enabled = true;
			((Control)TextBox16).Enabled = true;
			((Control)TextBox17).Enabled = true;
			((Control)TextBox18).Enabled = true;
			((Control)TextBox19).Enabled = true;
			((Control)TextBox20).Enabled = true;
			((Control)TextBox21).Enabled = true;
			((Control)TextBox22).Enabled = true;
			((Control)TextBox23).Enabled = true;
			((Control)TextBox24).Enabled = true;
			((Control)TextBox25).Enabled = true;
			((Control)TextBox26).Enabled = true;
			((Control)TextBox27).Enabled = true;
			((Control)TextBox28).Enabled = true;
			((Control)TextBox29).Enabled = true;
			((Control)TextBox30).Enabled = true;
			((Control)TextBox31).Enabled = true;
			((Control)TextBox32).Enabled = true;
			((Control)TextBox33).Enabled = true;
			((Control)TextBox34).Enabled = true;
			((Control)TextBox35).Enabled = true;
			((Control)TextBox36).Enabled = true;
			((Control)TextBox37).Enabled = true;
			((Control)TextBox38).Enabled = true;
			((Control)TextBox39).Enabled = true;
			((Control)TextBox40).Enabled = true;
			((Control)TextBox41).Enabled = true;
			((Control)TextBox42).Enabled = true;
			((Control)TextBox43).Enabled = true;
			((Control)TextBox44).Enabled = true;
			((Control)TextBox45).Enabled = true;
			((Control)TextBox46).Enabled = true;
			((Control)TextBox47).Enabled = true;
			((Control)TextBox48).Enabled = true;
			((Control)TextBox49).Enabled = true;
			((Control)TextBox50).Enabled = true;
			((Control)TextBox51).Enabled = true;
			((Control)TextBox52).Enabled = true;
			((Control)TextBox53).Enabled = true;
			((Control)TextBox54).Enabled = true;
			((Control)TextBox55).Enabled = true;
			((Control)TextBox56).Enabled = true;
			((Control)TextBox57).Enabled = true;
			((Control)TextBox58).Enabled = true;
			break;
		case 59:
			((Control)TextBox1).Enabled = true;
			((Control)TextBox2).Enabled = true;
			((Control)TextBox3).Enabled = true;
			((Control)TextBox4).Enabled = true;
			((Control)TextBox5).Enabled = true;
			((Control)TextBox6).Enabled = true;
			((Control)TextBox7).Enabled = true;
			((Control)TextBox8).Enabled = true;
			((Control)TextBox9).Enabled = true;
			((Control)TextBox10).Enabled = true;
			((Control)TextBox11).Enabled = true;
			((Control)TextBox12).Enabled = true;
			((Control)TextBox13).Enabled = true;
			((Control)TextBox14).Enabled = true;
			((Control)TextBox15).Enabled = true;
			((Control)TextBox16).Enabled = true;
			((Control)TextBox17).Enabled = true;
			((Control)TextBox18).Enabled = true;
			((Control)TextBox19).Enabled = true;
			((Control)TextBox20).Enabled = true;
			((Control)TextBox21).Enabled = true;
			((Control)TextBox22).Enabled = true;
			((Control)TextBox23).Enabled = true;
			((Control)TextBox24).Enabled = true;
			((Control)TextBox25).Enabled = true;
			((Control)TextBox26).Enabled = true;
			((Control)TextBox27).Enabled = true;
			((Control)TextBox28).Enabled = true;
			((Control)TextBox29).Enabled = true;
			((Control)TextBox30).Enabled = true;
			((Control)TextBox31).Enabled = true;
			((Control)TextBox32).Enabled = true;
			((Control)TextBox33).Enabled = true;
			((Control)TextBox34).Enabled = true;
			((Control)TextBox35).Enabled = true;
			((Control)TextBox36).Enabled = true;
			((Control)TextBox37).Enabled = true;
			((Control)TextBox38).Enabled = true;
			((Control)TextBox39).Enabled = true;
			((Control)TextBox40).Enabled = true;
			((Control)TextBox41).Enabled = true;
			((Control)TextBox42).Enabled = true;
			((Control)TextBox43).Enabled = true;
			((Control)TextBox44).Enabled = true;
			((Control)TextBox45).Enabled = true;
			((Control)TextBox46).Enabled = true;
			((Control)TextBox47).Enabled = true;
			((Control)TextBox48).Enabled = true;
			((Control)TextBox49).Enabled = true;
			((Control)TextBox50).Enabled = true;
			((Control)TextBox51).Enabled = true;
			((Control)TextBox52).Enabled = true;
			((Control)TextBox53).Enabled = true;
			((Control)TextBox54).Enabled = true;
			((Control)TextBox55).Enabled = true;
			((Control)TextBox56).Enabled = true;
			((Control)TextBox57).Enabled = true;
			((Control)TextBox58).Enabled = true;
			((Control)TextBox59).Enabled = true;
			break;
		case 60:
			((Control)TextBox1).Enabled = true;
			((Control)TextBox2).Enabled = true;
			((Control)TextBox3).Enabled = true;
			((Control)TextBox4).Enabled = true;
			((Control)TextBox5).Enabled = true;
			((Control)TextBox6).Enabled = true;
			((Control)TextBox7).Enabled = true;
			((Control)TextBox8).Enabled = true;
			((Control)TextBox9).Enabled = true;
			((Control)TextBox10).Enabled = true;
			((Control)TextBox11).Enabled = true;
			((Control)TextBox12).Enabled = true;
			((Control)TextBox13).Enabled = true;
			((Control)TextBox14).Enabled = true;
			((Control)TextBox15).Enabled = true;
			((Control)TextBox16).Enabled = true;
			((Control)TextBox17).Enabled = true;
			((Control)TextBox18).Enabled = true;
			((Control)TextBox19).Enabled = true;
			((Control)TextBox20).Enabled = true;
			((Control)TextBox21).Enabled = true;
			((Control)TextBox22).Enabled = true;
			((Control)TextBox23).Enabled = true;
			((Control)TextBox24).Enabled = true;
			((Control)TextBox25).Enabled = true;
			((Control)TextBox26).Enabled = true;
			((Control)TextBox27).Enabled = true;
			((Control)TextBox28).Enabled = true;
			((Control)TextBox29).Enabled = true;
			((Control)TextBox30).Enabled = true;
			((Control)TextBox31).Enabled = true;
			((Control)TextBox32).Enabled = true;
			((Control)TextBox33).Enabled = true;
			((Control)TextBox34).Enabled = true;
			((Control)TextBox35).Enabled = true;
			((Control)TextBox36).Enabled = true;
			((Control)TextBox37).Enabled = true;
			((Control)TextBox38).Enabled = true;
			((Control)TextBox39).Enabled = true;
			((Control)TextBox40).Enabled = true;
			((Control)TextBox41).Enabled = true;
			((Control)TextBox42).Enabled = true;
			((Control)TextBox43).Enabled = true;
			((Control)TextBox44).Enabled = true;
			((Control)TextBox45).Enabled = true;
			((Control)TextBox46).Enabled = true;
			((Control)TextBox47).Enabled = true;
			((Control)TextBox48).Enabled = true;
			((Control)TextBox49).Enabled = true;
			((Control)TextBox50).Enabled = true;
			((Control)TextBox51).Enabled = true;
			((Control)TextBox52).Enabled = true;
			((Control)TextBox53).Enabled = true;
			((Control)TextBox54).Enabled = true;
			((Control)TextBox55).Enabled = true;
			((Control)TextBox56).Enabled = true;
			((Control)TextBox57).Enabled = true;
			((Control)TextBox58).Enabled = true;
			((Control)TextBox59).Enabled = true;
			((Control)TextBox60).Enabled = true;
			break;
		}
	}

	public void 入力エラー確認()
	{
		if (((Control)TextBox1).Enabled)
		{
			エラーＮｏ = 1;
			if (Operators.CompareString(TextBox1.Text, "", false) == 0)
			{
				空白 = true;
				return;
			}
			txt = Convert.ToInt32(TextBox1.Text);
			曲の有無 = false;
			入力エラー確認2();
			if (!曲の有無)
			{
				return;
			}
		}
		if (((Control)TextBox2).Enabled)
		{
			エラーＮｏ = 2;
			if (Operators.CompareString(TextBox2.Text, "", false) == 0)
			{
				空白 = true;
				return;
			}
			txt = Convert.ToInt32(TextBox2.Text);
			曲の有無 = false;
			入力エラー確認2();
			if (!曲の有無)
			{
				return;
			}
		}
		if (((Control)TextBox3).Enabled)
		{
			エラーＮｏ = 3;
			if (Operators.CompareString(TextBox3.Text, "", false) == 0)
			{
				空白 = true;
				return;
			}
			txt = Convert.ToInt32(TextBox3.Text);
			曲の有無 = false;
			入力エラー確認2();
			if (!曲の有無)
			{
				return;
			}
		}
		if (((Control)TextBox4).Enabled)
		{
			エラーＮｏ = 4;
			if (Operators.CompareString(TextBox4.Text, "", false) == 0)
			{
				空白 = true;
				return;
			}
			txt = Convert.ToInt32(TextBox4.Text);
			曲の有無 = false;
			入力エラー確認2();
			if (!曲の有無)
			{
				return;
			}
		}
		if (((Control)TextBox5).Enabled)
		{
			エラーＮｏ = 5;
			if (Operators.CompareString(TextBox5.Text, "", false) == 0)
			{
				空白 = true;
				return;
			}
			txt = Convert.ToInt32(TextBox5.Text);
			曲の有無 = false;
			入力エラー確認2();
			if (!曲の有無)
			{
				return;
			}
		}
		if (((Control)TextBox6).Enabled)
		{
			エラーＮｏ = 6;
			if (Operators.CompareString(TextBox6.Text, "", false) == 0)
			{
				空白 = true;
				return;
			}
			txt = Convert.ToInt32(TextBox6.Text);
			曲の有無 = false;
			入力エラー確認2();
			if (!曲の有無)
			{
				return;
			}
		}
		if (((Control)TextBox7).Enabled)
		{
			エラーＮｏ = 7;
			if (Operators.CompareString(TextBox7.Text, "", false) == 0)
			{
				空白 = true;
				return;
			}
			txt = Convert.ToInt32(TextBox7.Text);
			曲の有無 = false;
			入力エラー確認2();
			if (!曲の有無)
			{
				return;
			}
		}
		if (((Control)TextBox8).Enabled)
		{
			エラーＮｏ = 8;
			if (Operators.CompareString(TextBox8.Text, "", false) == 0)
			{
				空白 = true;
				return;
			}
			txt = Convert.ToInt32(TextBox8.Text);
			曲の有無 = false;
			入力エラー確認2();
			if (!曲の有無)
			{
				return;
			}
		}
		if (((Control)TextBox9).Enabled)
		{
			エラーＮｏ = 9;
			if (Operators.CompareString(TextBox9.Text, "", false) == 0)
			{
				空白 = true;
				return;
			}
			txt = Convert.ToInt32(TextBox9.Text);
			曲の有無 = false;
			入力エラー確認2();
			if (!曲の有無)
			{
				return;
			}
		}
		if (((Control)TextBox10).Enabled)
		{
			エラーＮｏ = 10;
			if (Operators.CompareString(TextBox10.Text, "", false) == 0)
			{
				空白 = true;
				return;
			}
			txt = Convert.ToInt32(TextBox10.Text);
			曲の有無 = false;
			入力エラー確認2();
			if (!曲の有無)
			{
				return;
			}
		}
		if (((Control)TextBox11).Enabled)
		{
			エラーＮｏ = 11;
			if (Operators.CompareString(TextBox11.Text, "", false) == 0)
			{
				空白 = true;
				return;
			}
			txt = Convert.ToInt32(TextBox11.Text);
			曲の有無 = false;
			入力エラー確認2();
			if (!曲の有無)
			{
				return;
			}
		}
		if (((Control)TextBox12).Enabled)
		{
			エラーＮｏ = 12;
			if (Operators.CompareString(TextBox12.Text, "", false) == 0)
			{
				空白 = true;
				return;
			}
			txt = Convert.ToInt32(TextBox12.Text);
			曲の有無 = false;
			入力エラー確認2();
			if (!曲の有無)
			{
				return;
			}
		}
		if (((Control)TextBox13).Enabled)
		{
			エラーＮｏ = 13;
			if (Operators.CompareString(TextBox13.Text, "", false) == 0)
			{
				空白 = true;
				return;
			}
			txt = Convert.ToInt32(TextBox13.Text);
			曲の有無 = false;
			入力エラー確認2();
			if (!曲の有無)
			{
				return;
			}
		}
		if (((Control)TextBox14).Enabled)
		{
			エラーＮｏ = 14;
			if (Operators.CompareString(TextBox14.Text, "", false) == 0)
			{
				空白 = true;
				return;
			}
			txt = Convert.ToInt32(TextBox14.Text);
			曲の有無 = false;
			入力エラー確認2();
			if (!曲の有無)
			{
				return;
			}
		}
		if (((Control)TextBox15).Enabled)
		{
			エラーＮｏ = 15;
			if (Operators.CompareString(TextBox15.Text, "", false) == 0)
			{
				空白 = true;
				return;
			}
			txt = Convert.ToInt32(TextBox15.Text);
			曲の有無 = false;
			入力エラー確認2();
			if (!曲の有無)
			{
				return;
			}
		}
		if (((Control)TextBox16).Enabled)
		{
			エラーＮｏ = 16;
			if (Operators.CompareString(TextBox16.Text, "", false) == 0)
			{
				空白 = true;
				return;
			}
			txt = Convert.ToInt32(TextBox16.Text);
			曲の有無 = false;
			入力エラー確認2();
			if (!曲の有無)
			{
				return;
			}
		}
		if (((Control)TextBox17).Enabled)
		{
			エラーＮｏ = 17;
			if (Operators.CompareString(TextBox17.Text, "", false) == 0)
			{
				空白 = true;
				return;
			}
			txt = Convert.ToInt32(TextBox17.Text);
			曲の有無 = false;
			入力エラー確認2();
			if (!曲の有無)
			{
				return;
			}
		}
		if (((Control)TextBox18).Enabled)
		{
			エラーＮｏ = 18;
			if (Operators.CompareString(TextBox18.Text, "", false) == 0)
			{
				空白 = true;
				return;
			}
			txt = Convert.ToInt32(TextBox18.Text);
			曲の有無 = false;
			入力エラー確認2();
			if (!曲の有無)
			{
				return;
			}
		}
		if (((Control)TextBox19).Enabled)
		{
			エラーＮｏ = 19;
			if (Operators.CompareString(TextBox19.Text, "", false) == 0)
			{
				空白 = true;
				return;
			}
			txt = Convert.ToInt32(TextBox19.Text);
			曲の有無 = false;
			入力エラー確認2();
			if (!曲の有無)
			{
				return;
			}
		}
		if (((Control)TextBox20).Enabled)
		{
			エラーＮｏ = 20;
			if (Operators.CompareString(TextBox20.Text, "", false) == 0)
			{
				空白 = true;
				return;
			}
			txt = Convert.ToInt32(TextBox20.Text);
			曲の有無 = false;
			入力エラー確認2();
			if (!曲の有無)
			{
				return;
			}
		}
		if (((Control)TextBox21).Enabled)
		{
			エラーＮｏ = 21;
			if (Operators.CompareString(TextBox21.Text, "", false) == 0)
			{
				空白 = true;
				return;
			}
			txt = Convert.ToInt32(TextBox21.Text);
			曲の有無 = false;
			入力エラー確認2();
			if (!曲の有無)
			{
				return;
			}
		}
		if (((Control)TextBox22).Enabled)
		{
			エラーＮｏ = 22;
			if (Operators.CompareString(TextBox22.Text, "", false) == 0)
			{
				空白 = true;
				return;
			}
			txt = Convert.ToInt32(TextBox22.Text);
			曲の有無 = false;
			入力エラー確認2();
			if (!曲の有無)
			{
				return;
			}
		}
		if (((Control)TextBox23).Enabled)
		{
			エラーＮｏ = 23;
			if (Operators.CompareString(TextBox23.Text, "", false) == 0)
			{
				空白 = true;
				return;
			}
			txt = Convert.ToInt32(TextBox23.Text);
			曲の有無 = false;
			入力エラー確認2();
			if (!曲の有無)
			{
				return;
			}
		}
		if (((Control)TextBox24).Enabled)
		{
			エラーＮｏ = 24;
			if (Operators.CompareString(TextBox24.Text, "", false) == 0)
			{
				空白 = true;
				return;
			}
			txt = Convert.ToInt32(TextBox24.Text);
			曲の有無 = false;
			入力エラー確認2();
			if (!曲の有無)
			{
				return;
			}
		}
		if (((Control)TextBox25).Enabled)
		{
			エラーＮｏ = 25;
			if (Operators.CompareString(TextBox25.Text, "", false) == 0)
			{
				空白 = true;
				return;
			}
			txt = Convert.ToInt32(TextBox25.Text);
			曲の有無 = false;
			入力エラー確認2();
			if (!曲の有無)
			{
				return;
			}
		}
		if (((Control)TextBox26).Enabled)
		{
			エラーＮｏ = 26;
			if (Operators.CompareString(TextBox26.Text, "", false) == 0)
			{
				空白 = true;
				return;
			}
			txt = Convert.ToInt32(TextBox26.Text);
			曲の有無 = false;
			入力エラー確認2();
			if (!曲の有無)
			{
				return;
			}
		}
		if (((Control)TextBox27).Enabled)
		{
			エラーＮｏ = 27;
			if (Operators.CompareString(TextBox27.Text, "", false) == 0)
			{
				空白 = true;
				return;
			}
			txt = Convert.ToInt32(TextBox27.Text);
			曲の有無 = false;
			入力エラー確認2();
			if (!曲の有無)
			{
				return;
			}
		}
		if (((Control)TextBox28).Enabled)
		{
			エラーＮｏ = 28;
			if (Operators.CompareString(TextBox28.Text, "", false) == 0)
			{
				空白 = true;
				return;
			}
			txt = Convert.ToInt32(TextBox28.Text);
			曲の有無 = false;
			入力エラー確認2();
			if (!曲の有無)
			{
				return;
			}
		}
		if (((Control)TextBox29).Enabled)
		{
			エラーＮｏ = 29;
			if (Operators.CompareString(TextBox29.Text, "", false) == 0)
			{
				空白 = true;
				return;
			}
			txt = Convert.ToInt32(TextBox29.Text);
			曲の有無 = false;
			入力エラー確認2();
			if (!曲の有無)
			{
				return;
			}
		}
		if (((Control)TextBox30).Enabled)
		{
			エラーＮｏ = 30;
			if (Operators.CompareString(TextBox30.Text, "", false) == 0)
			{
				空白 = true;
				return;
			}
			txt = Convert.ToInt32(TextBox30.Text);
			曲の有無 = false;
			入力エラー確認2();
			if (!曲の有無)
			{
				return;
			}
		}
		if (((Control)TextBox31).Enabled)
		{
			エラーＮｏ = 31;
			if (Operators.CompareString(TextBox31.Text, "", false) == 0)
			{
				空白 = true;
				return;
			}
			txt = Convert.ToInt32(TextBox31.Text);
			曲の有無 = false;
			入力エラー確認2();
			if (!曲の有無)
			{
				return;
			}
		}
		if (((Control)TextBox32).Enabled)
		{
			エラーＮｏ = 32;
			if (Operators.CompareString(TextBox32.Text, "", false) == 0)
			{
				空白 = true;
				return;
			}
			txt = Convert.ToInt32(TextBox32.Text);
			曲の有無 = false;
			入力エラー確認2();
			if (!曲の有無)
			{
				return;
			}
		}
		if (((Control)TextBox33).Enabled)
		{
			エラーＮｏ = 33;
			if (Operators.CompareString(TextBox33.Text, "", false) == 0)
			{
				空白 = true;
				return;
			}
			txt = Convert.ToInt32(TextBox33.Text);
			曲の有無 = false;
			入力エラー確認2();
			if (!曲の有無)
			{
				return;
			}
		}
		if (((Control)TextBox34).Enabled)
		{
			エラーＮｏ = 34;
			if (Operators.CompareString(TextBox34.Text, "", false) == 0)
			{
				空白 = true;
				return;
			}
			txt = Convert.ToInt32(TextBox34.Text);
			曲の有無 = false;
			入力エラー確認2();
			if (!曲の有無)
			{
				return;
			}
		}
		if (((Control)TextBox35).Enabled)
		{
			エラーＮｏ = 35;
			if (Operators.CompareString(TextBox35.Text, "", false) == 0)
			{
				空白 = true;
				return;
			}
			txt = Convert.ToInt32(TextBox35.Text);
			曲の有無 = false;
			入力エラー確認2();
			if (!曲の有無)
			{
				return;
			}
		}
		if (((Control)TextBox36).Enabled)
		{
			エラーＮｏ = 36;
			if (Operators.CompareString(TextBox36.Text, "", false) == 0)
			{
				空白 = true;
				return;
			}
			txt = Convert.ToInt32(TextBox36.Text);
			曲の有無 = false;
			入力エラー確認2();
			if (!曲の有無)
			{
				return;
			}
		}
		if (((Control)TextBox37).Enabled)
		{
			エラーＮｏ = 37;
			if (Operators.CompareString(TextBox37.Text, "", false) == 0)
			{
				空白 = true;
				return;
			}
			txt = Convert.ToInt32(TextBox37.Text);
			曲の有無 = false;
			入力エラー確認2();
			if (!曲の有無)
			{
				return;
			}
		}
		if (((Control)TextBox38).Enabled)
		{
			エラーＮｏ = 38;
			if (Operators.CompareString(TextBox38.Text, "", false) == 0)
			{
				空白 = true;
				return;
			}
			txt = Convert.ToInt32(TextBox38.Text);
			曲の有無 = false;
			入力エラー確認2();
			if (!曲の有無)
			{
				return;
			}
		}
		if (((Control)TextBox39).Enabled)
		{
			エラーＮｏ = 39;
			if (Operators.CompareString(TextBox39.Text, "", false) == 0)
			{
				空白 = true;
				return;
			}
			txt = Convert.ToInt32(TextBox39.Text);
			曲の有無 = false;
			入力エラー確認2();
			if (!曲の有無)
			{
				return;
			}
		}
		if (((Control)TextBox40).Enabled)
		{
			エラーＮｏ = 40;
			if (Operators.CompareString(TextBox40.Text, "", false) == 0)
			{
				空白 = true;
				return;
			}
			txt = Convert.ToInt32(TextBox40.Text);
			曲の有無 = false;
			入力エラー確認2();
			if (!曲の有無)
			{
				return;
			}
		}
		if (((Control)TextBox41).Enabled)
		{
			エラーＮｏ = 41;
			if (Operators.CompareString(TextBox41.Text, "", false) == 0)
			{
				空白 = true;
				return;
			}
			txt = Convert.ToInt32(TextBox41.Text);
			曲の有無 = false;
			入力エラー確認2();
			if (!曲の有無)
			{
				return;
			}
		}
		if (((Control)TextBox42).Enabled)
		{
			エラーＮｏ = 42;
			if (Operators.CompareString(TextBox42.Text, "", false) == 0)
			{
				空白 = true;
				return;
			}
			txt = Convert.ToInt32(TextBox42.Text);
			曲の有無 = false;
			入力エラー確認2();
			if (!曲の有無)
			{
				return;
			}
		}
		if (((Control)TextBox43).Enabled)
		{
			エラーＮｏ = 43;
			if (Operators.CompareString(TextBox43.Text, "", false) == 0)
			{
				空白 = true;
				return;
			}
			txt = Convert.ToInt32(TextBox43.Text);
			曲の有無 = false;
			入力エラー確認2();
			if (!曲の有無)
			{
				return;
			}
		}
		if (((Control)TextBox44).Enabled)
		{
			エラーＮｏ = 44;
			if (Operators.CompareString(TextBox44.Text, "", false) == 0)
			{
				空白 = true;
				return;
			}
			txt = Convert.ToInt32(TextBox44.Text);
			曲の有無 = false;
			入力エラー確認2();
			if (!曲の有無)
			{
				return;
			}
		}
		if (((Control)TextBox45).Enabled)
		{
			エラーＮｏ = 45;
			if (Operators.CompareString(TextBox45.Text, "", false) == 0)
			{
				空白 = true;
				return;
			}
			txt = Convert.ToInt32(TextBox45.Text);
			曲の有無 = false;
			入力エラー確認2();
			if (!曲の有無)
			{
				return;
			}
		}
		if (((Control)TextBox46).Enabled)
		{
			エラーＮｏ = 46;
			if (Operators.CompareString(TextBox46.Text, "", false) == 0)
			{
				空白 = true;
				return;
			}
			txt = Convert.ToInt32(TextBox46.Text);
			曲の有無 = false;
			入力エラー確認2();
			if (!曲の有無)
			{
				return;
			}
		}
		if (((Control)TextBox47).Enabled)
		{
			エラーＮｏ = 47;
			if (Operators.CompareString(TextBox47.Text, "", false) == 0)
			{
				空白 = true;
				return;
			}
			txt = Convert.ToInt32(TextBox47.Text);
			曲の有無 = false;
			入力エラー確認2();
			if (!曲の有無)
			{
				return;
			}
		}
		if (((Control)TextBox48).Enabled)
		{
			エラーＮｏ = 48;
			if (Operators.CompareString(TextBox48.Text, "", false) == 0)
			{
				空白 = true;
				return;
			}
			txt = Convert.ToInt32(TextBox48.Text);
			曲の有無 = false;
			入力エラー確認2();
			if (!曲の有無)
			{
				return;
			}
		}
		if (((Control)TextBox49).Enabled)
		{
			エラーＮｏ = 49;
			if (Operators.CompareString(TextBox49.Text, "", false) == 0)
			{
				空白 = true;
				return;
			}
			txt = Convert.ToInt32(TextBox49.Text);
			曲の有無 = false;
			入力エラー確認2();
			if (!曲の有無)
			{
				return;
			}
		}
		if (((Control)TextBox50).Enabled)
		{
			エラーＮｏ = 50;
			if (Operators.CompareString(TextBox50.Text, "", false) == 0)
			{
				空白 = true;
				return;
			}
			txt = Convert.ToInt32(TextBox50.Text);
			曲の有無 = false;
			入力エラー確認2();
			if (!曲の有無)
			{
				return;
			}
		}
		if (((Control)TextBox51).Enabled)
		{
			エラーＮｏ = 51;
			if (Operators.CompareString(TextBox51.Text, "", false) == 0)
			{
				空白 = true;
				return;
			}
			txt = Convert.ToInt32(TextBox51.Text);
			曲の有無 = false;
			入力エラー確認2();
			if (!曲の有無)
			{
				return;
			}
		}
		if (((Control)TextBox52).Enabled)
		{
			エラーＮｏ = 52;
			if (Operators.CompareString(TextBox52.Text, "", false) == 0)
			{
				空白 = true;
				return;
			}
			txt = Convert.ToInt32(TextBox52.Text);
			曲の有無 = false;
			入力エラー確認2();
			if (!曲の有無)
			{
				return;
			}
		}
		if (((Control)TextBox53).Enabled)
		{
			エラーＮｏ = 53;
			if (Operators.CompareString(TextBox53.Text, "", false) == 0)
			{
				空白 = true;
				return;
			}
			txt = Convert.ToInt32(TextBox53.Text);
			曲の有無 = false;
			入力エラー確認2();
			if (!曲の有無)
			{
				return;
			}
		}
		if (((Control)TextBox54).Enabled)
		{
			エラーＮｏ = 54;
			if (Operators.CompareString(TextBox54.Text, "", false) == 0)
			{
				空白 = true;
				return;
			}
			txt = Convert.ToInt32(TextBox54.Text);
			曲の有無 = false;
			入力エラー確認2();
			if (!曲の有無)
			{
				return;
			}
		}
		if (((Control)TextBox55).Enabled)
		{
			エラーＮｏ = 55;
			if (Operators.CompareString(TextBox55.Text, "", false) == 0)
			{
				空白 = true;
				return;
			}
			txt = Convert.ToInt32(TextBox55.Text);
			曲の有無 = false;
			入力エラー確認2();
			if (!曲の有無)
			{
				return;
			}
		}
		if (((Control)TextBox56).Enabled)
		{
			エラーＮｏ = 56;
			if (Operators.CompareString(TextBox56.Text, "", false) == 0)
			{
				空白 = true;
				return;
			}
			txt = Convert.ToInt32(TextBox56.Text);
			曲の有無 = false;
			入力エラー確認2();
			if (!曲の有無)
			{
				return;
			}
		}
		if (((Control)TextBox57).Enabled)
		{
			エラーＮｏ = 57;
			if (Operators.CompareString(TextBox57.Text, "", false) == 0)
			{
				空白 = true;
				return;
			}
			txt = Convert.ToInt32(TextBox57.Text);
			曲の有無 = false;
			入力エラー確認2();
			if (!曲の有無)
			{
				return;
			}
		}
		if (((Control)TextBox58).Enabled)
		{
			エラーＮｏ = 58;
			if (Operators.CompareString(TextBox58.Text, "", false) == 0)
			{
				空白 = true;
				return;
			}
			txt = Convert.ToInt32(TextBox58.Text);
			曲の有無 = false;
			入力エラー確認2();
			if (!曲の有無)
			{
				return;
			}
		}
		if (((Control)TextBox59).Enabled)
		{
			エラーＮｏ = 59;
			if (Operators.CompareString(TextBox59.Text, "", false) == 0)
			{
				空白 = true;
				return;
			}
			txt = Convert.ToInt32(TextBox59.Text);
			曲の有無 = false;
			入力エラー確認2();
			if (!曲の有無)
			{
				return;
			}
		}
		if (!((Control)TextBox60).Enabled)
		{
			return;
		}
		エラーＮｏ = 60;
		if (Operators.CompareString(TextBox60.Text, "", false) == 0)
		{
			空白 = true;
			return;
		}
		txt = Convert.ToInt32(TextBox60.Text);
		曲の有無 = false;
		入力エラー確認2();
		if (曲の有無)
		{
		}
	}

	public void 入力エラー確認2()
	{
		checked
		{
			int num = ArDataGBS2[initdata + 14] - 1;
			for (int i = 0; i <= num; i++)
			{
				if (曲データ[i] == txt)
				{
					GBS編集データ[エラーＮｏ - 1] = 曲データ[i];
					曲の有無 = true;
					break;
				}
			}
		}
	}

	private void TextBox_KeyPress(object sender, KeyPressEventArgs e)
	{
		if (((e.KeyChar < '0') | (e.KeyChar > '9')) & (Operators.CompareString(Conversions.ToString(e.KeyChar), "\b", false) != 0))
		{
			e.Handled = true;
		}
	}

	private void Button4_Click(object sender, EventArgs e)
	{
		テキスト_クリア();
	}

	private void ListView_可能BGM_ItemDrag(object sender, ItemDragEventArgs e)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		ListViewItem val = new ListViewItem();
		val = ListView_可能BGM.SelectedItems[0];
		string text = val.Text;
		((Control)this).DoDragDrop((object)text, (DragDropEffects)1);
	}

	private void TextBox1_DragEnter(object sender, DragEventArgs e)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		ListViewItem val = new ListViewItem();
		val = ListView_可能BGM.SelectedItems[0];
		if (e.Data.GetDataPresent(typeof(string)) && Operators.CompareString(Conversions.ToString(e.Data.GetData(typeof(string))), val.Text, false) == 0)
		{
			e.Effect = (DragDropEffects)1;
		}
	}

	private void TextBox1_DragDrop(object sender, DragEventArgs e)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		ListViewItem val = new ListViewItem();
		val = ListView_可能BGM.SelectedItems[0];
		if (e.Data.GetDataPresent(typeof(string)) && Operators.CompareString(Conversions.ToString(e.Data.GetData(typeof(string))), val.Text, false) == 0)
		{
			TextBox1.Text = val.Text;
		}
	}

	private void TextBox2_DragDrop(object sender, DragEventArgs e)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		ListViewItem val = new ListViewItem();
		val = ListView_可能BGM.SelectedItems[0];
		if (e.Data.GetDataPresent(typeof(string)) && Operators.CompareString(Conversions.ToString(e.Data.GetData(typeof(string))), val.Text, false) == 0)
		{
			TextBox2.Text = val.Text;
		}
	}

	private void TextBox3_DragDrop(object sender, DragEventArgs e)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		ListViewItem val = new ListViewItem();
		val = ListView_可能BGM.SelectedItems[0];
		if (e.Data.GetDataPresent(typeof(string)) && Operators.CompareString(Conversions.ToString(e.Data.GetData(typeof(string))), val.Text, false) == 0)
		{
			TextBox3.Text = val.Text;
		}
	}

	private void TextBox4_DragDrop(object sender, DragEventArgs e)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		ListViewItem val = new ListViewItem();
		val = ListView_可能BGM.SelectedItems[0];
		if (e.Data.GetDataPresent(typeof(string)) && Operators.CompareString(Conversions.ToString(e.Data.GetData(typeof(string))), val.Text, false) == 0)
		{
			TextBox4.Text = val.Text;
		}
	}

	private void TextBox5_DragDrop(object sender, DragEventArgs e)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		ListViewItem val = new ListViewItem();
		val = ListView_可能BGM.SelectedItems[0];
		if (e.Data.GetDataPresent(typeof(string)) && Operators.CompareString(Conversions.ToString(e.Data.GetData(typeof(string))), val.Text, false) == 0)
		{
			TextBox5.Text = val.Text;
		}
	}

	private void TextBox6_DragDrop(object sender, DragEventArgs e)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		ListViewItem val = new ListViewItem();
		val = ListView_可能BGM.SelectedItems[0];
		if (e.Data.GetDataPresent(typeof(string)) && Operators.CompareString(Conversions.ToString(e.Data.GetData(typeof(string))), val.Text, false) == 0)
		{
			TextBox6.Text = val.Text;
		}
	}

	private void TextBox7_DragDrop(object sender, DragEventArgs e)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		ListViewItem val = new ListViewItem();
		val = ListView_可能BGM.SelectedItems[0];
		if (e.Data.GetDataPresent(typeof(string)) && Operators.CompareString(Conversions.ToString(e.Data.GetData(typeof(string))), val.Text, false) == 0)
		{
			TextBox7.Text = val.Text;
		}
	}

	private void TextBox8_DragDrop(object sender, DragEventArgs e)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		ListViewItem val = new ListViewItem();
		val = ListView_可能BGM.SelectedItems[0];
		if (e.Data.GetDataPresent(typeof(string)) && Operators.CompareString(Conversions.ToString(e.Data.GetData(typeof(string))), val.Text, false) == 0)
		{
			TextBox8.Text = val.Text;
		}
	}

	private void TextBox9_DragDrop(object sender, DragEventArgs e)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		ListViewItem val = new ListViewItem();
		val = ListView_可能BGM.SelectedItems[0];
		if (e.Data.GetDataPresent(typeof(string)) && Operators.CompareString(Conversions.ToString(e.Data.GetData(typeof(string))), val.Text, false) == 0)
		{
			TextBox9.Text = val.Text;
		}
	}

	private void TextBox10_DragDrop(object sender, DragEventArgs e)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		ListViewItem val = new ListViewItem();
		val = ListView_可能BGM.SelectedItems[0];
		if (e.Data.GetDataPresent(typeof(string)) && Operators.CompareString(Conversions.ToString(e.Data.GetData(typeof(string))), val.Text, false) == 0)
		{
			TextBox10.Text = val.Text;
		}
	}

	private void TextBox11_DragDrop(object sender, DragEventArgs e)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		ListViewItem val = new ListViewItem();
		val = ListView_可能BGM.SelectedItems[0];
		if (e.Data.GetDataPresent(typeof(string)) && Operators.CompareString(Conversions.ToString(e.Data.GetData(typeof(string))), val.Text, false) == 0)
		{
			TextBox11.Text = val.Text;
		}
	}

	private void TextBox12_DragDrop(object sender, DragEventArgs e)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		ListViewItem val = new ListViewItem();
		val = ListView_可能BGM.SelectedItems[0];
		if (e.Data.GetDataPresent(typeof(string)) && Operators.CompareString(Conversions.ToString(e.Data.GetData(typeof(string))), val.Text, false) == 0)
		{
			TextBox12.Text = val.Text;
		}
	}

	private void TextBox13_DragDrop(object sender, DragEventArgs e)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		ListViewItem val = new ListViewItem();
		val = ListView_可能BGM.SelectedItems[0];
		if (e.Data.GetDataPresent(typeof(string)) && Operators.CompareString(Conversions.ToString(e.Data.GetData(typeof(string))), val.Text, false) == 0)
		{
			TextBox13.Text = val.Text;
		}
	}

	private void TextBox14_DragDrop(object sender, DragEventArgs e)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		ListViewItem val = new ListViewItem();
		val = ListView_可能BGM.SelectedItems[0];
		if (e.Data.GetDataPresent(typeof(string)) && Operators.CompareString(Conversions.ToString(e.Data.GetData(typeof(string))), val.Text, false) == 0)
		{
			TextBox14.Text = val.Text;
		}
	}

	private void TextBox15_DragDrop(object sender, DragEventArgs e)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		ListViewItem val = new ListViewItem();
		val = ListView_可能BGM.SelectedItems[0];
		if (e.Data.GetDataPresent(typeof(string)) && Operators.CompareString(Conversions.ToString(e.Data.GetData(typeof(string))), val.Text, false) == 0)
		{
			TextBox15.Text = val.Text;
		}
	}

	private void TextBox16_DragDrop(object sender, DragEventArgs e)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		ListViewItem val = new ListViewItem();
		val = ListView_可能BGM.SelectedItems[0];
		if (e.Data.GetDataPresent(typeof(string)) && Operators.CompareString(Conversions.ToString(e.Data.GetData(typeof(string))), val.Text, false) == 0)
		{
			TextBox16.Text = val.Text;
		}
	}

	private void TextBox17_DragDrop(object sender, DragEventArgs e)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		ListViewItem val = new ListViewItem();
		val = ListView_可能BGM.SelectedItems[0];
		if (e.Data.GetDataPresent(typeof(string)) && Operators.CompareString(Conversions.ToString(e.Data.GetData(typeof(string))), val.Text, false) == 0)
		{
			TextBox17.Text = val.Text;
		}
	}

	private void TextBox18_DragDrop(object sender, DragEventArgs e)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		ListViewItem val = new ListViewItem();
		val = ListView_可能BGM.SelectedItems[0];
		if (e.Data.GetDataPresent(typeof(string)) && Operators.CompareString(Conversions.ToString(e.Data.GetData(typeof(string))), val.Text, false) == 0)
		{
			TextBox18.Text = val.Text;
		}
	}

	private void TextBox19_DragDrop(object sender, DragEventArgs e)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		ListViewItem val = new ListViewItem();
		val = ListView_可能BGM.SelectedItems[0];
		if (e.Data.GetDataPresent(typeof(string)) && Operators.CompareString(Conversions.ToString(e.Data.GetData(typeof(string))), val.Text, false) == 0)
		{
			TextBox19.Text = val.Text;
		}
	}

	private void TextBox20_DragDrop(object sender, DragEventArgs e)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		ListViewItem val = new ListViewItem();
		val = ListView_可能BGM.SelectedItems[0];
		if (e.Data.GetDataPresent(typeof(string)) && Operators.CompareString(Conversions.ToString(e.Data.GetData(typeof(string))), val.Text, false) == 0)
		{
			TextBox20.Text = val.Text;
		}
	}

	private void TextBox21_DragDrop(object sender, DragEventArgs e)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		ListViewItem val = new ListViewItem();
		val = ListView_可能BGM.SelectedItems[0];
		if (e.Data.GetDataPresent(typeof(string)) && Operators.CompareString(Conversions.ToString(e.Data.GetData(typeof(string))), val.Text, false) == 0)
		{
			TextBox21.Text = val.Text;
		}
	}

	private void TextBox22_DragDrop(object sender, DragEventArgs e)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		ListViewItem val = new ListViewItem();
		val = ListView_可能BGM.SelectedItems[0];
		if (e.Data.GetDataPresent(typeof(string)) && Operators.CompareString(Conversions.ToString(e.Data.GetData(typeof(string))), val.Text, false) == 0)
		{
			TextBox22.Text = val.Text;
		}
	}

	private void TextBox23_DragDrop(object sender, DragEventArgs e)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		ListViewItem val = new ListViewItem();
		val = ListView_可能BGM.SelectedItems[0];
		if (e.Data.GetDataPresent(typeof(string)) && Operators.CompareString(Conversions.ToString(e.Data.GetData(typeof(string))), val.Text, false) == 0)
		{
			TextBox23.Text = val.Text;
		}
	}

	private void TextBox24_DragDrop(object sender, DragEventArgs e)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		ListViewItem val = new ListViewItem();
		val = ListView_可能BGM.SelectedItems[0];
		if (e.Data.GetDataPresent(typeof(string)) && Operators.CompareString(Conversions.ToString(e.Data.GetData(typeof(string))), val.Text, false) == 0)
		{
			TextBox24.Text = val.Text;
		}
	}

	private void TextBox25_DragDrop(object sender, DragEventArgs e)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		ListViewItem val = new ListViewItem();
		val = ListView_可能BGM.SelectedItems[0];
		if (e.Data.GetDataPresent(typeof(string)) && Operators.CompareString(Conversions.ToString(e.Data.GetData(typeof(string))), val.Text, false) == 0)
		{
			TextBox25.Text = val.Text;
		}
	}

	private void TextBox26_DragDrop(object sender, DragEventArgs e)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		ListViewItem val = new ListViewItem();
		val = ListView_可能BGM.SelectedItems[0];
		if (e.Data.GetDataPresent(typeof(string)) && Operators.CompareString(Conversions.ToString(e.Data.GetData(typeof(string))), val.Text, false) == 0)
		{
			TextBox26.Text = val.Text;
		}
	}

	private void TextBox27_DragDrop(object sender, DragEventArgs e)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		ListViewItem val = new ListViewItem();
		val = ListView_可能BGM.SelectedItems[0];
		if (e.Data.GetDataPresent(typeof(string)) && Operators.CompareString(Conversions.ToString(e.Data.GetData(typeof(string))), val.Text, false) == 0)
		{
			TextBox27.Text = val.Text;
		}
	}

	private void TextBox28_DragDrop(object sender, DragEventArgs e)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		ListViewItem val = new ListViewItem();
		val = ListView_可能BGM.SelectedItems[0];
		if (e.Data.GetDataPresent(typeof(string)) && Operators.CompareString(Conversions.ToString(e.Data.GetData(typeof(string))), val.Text, false) == 0)
		{
			TextBox28.Text = val.Text;
		}
	}

	private void TextBox29_DragDrop(object sender, DragEventArgs e)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		ListViewItem val = new ListViewItem();
		val = ListView_可能BGM.SelectedItems[0];
		if (e.Data.GetDataPresent(typeof(string)) && Operators.CompareString(Conversions.ToString(e.Data.GetData(typeof(string))), val.Text, false) == 0)
		{
			TextBox29.Text = val.Text;
		}
	}

	private void TextBox30_DragDrop(object sender, DragEventArgs e)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		ListViewItem val = new ListViewItem();
		val = ListView_可能BGM.SelectedItems[0];
		if (e.Data.GetDataPresent(typeof(string)) && Operators.CompareString(Conversions.ToString(e.Data.GetData(typeof(string))), val.Text, false) == 0)
		{
			TextBox30.Text = val.Text;
		}
	}

	private void TextBox31_DragDrop(object sender, DragEventArgs e)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		ListViewItem val = new ListViewItem();
		val = ListView_可能BGM.SelectedItems[0];
		if (e.Data.GetDataPresent(typeof(string)) && Operators.CompareString(Conversions.ToString(e.Data.GetData(typeof(string))), val.Text, false) == 0)
		{
			TextBox31.Text = val.Text;
		}
	}

	private void TextBox32_DragDrop(object sender, DragEventArgs e)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		ListViewItem val = new ListViewItem();
		val = ListView_可能BGM.SelectedItems[0];
		if (e.Data.GetDataPresent(typeof(string)) && Operators.CompareString(Conversions.ToString(e.Data.GetData(typeof(string))), val.Text, false) == 0)
		{
			TextBox32.Text = val.Text;
		}
	}

	private void TextBox33_DragDrop(object sender, DragEventArgs e)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		ListViewItem val = new ListViewItem();
		val = ListView_可能BGM.SelectedItems[0];
		if (e.Data.GetDataPresent(typeof(string)) && Operators.CompareString(Conversions.ToString(e.Data.GetData(typeof(string))), val.Text, false) == 0)
		{
			TextBox33.Text = val.Text;
		}
	}

	private void TextBox34_DragDrop(object sender, DragEventArgs e)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		ListViewItem val = new ListViewItem();
		val = ListView_可能BGM.SelectedItems[0];
		if (e.Data.GetDataPresent(typeof(string)) && Operators.CompareString(Conversions.ToString(e.Data.GetData(typeof(string))), val.Text, false) == 0)
		{
			TextBox34.Text = val.Text;
		}
	}

	private void TextBox35_DragDrop(object sender, DragEventArgs e)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		ListViewItem val = new ListViewItem();
		val = ListView_可能BGM.SelectedItems[0];
		if (e.Data.GetDataPresent(typeof(string)) && Operators.CompareString(Conversions.ToString(e.Data.GetData(typeof(string))), val.Text, false) == 0)
		{
			TextBox35.Text = val.Text;
		}
	}

	private void TextBox36_DragDrop(object sender, DragEventArgs e)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		ListViewItem val = new ListViewItem();
		val = ListView_可能BGM.SelectedItems[0];
		if (e.Data.GetDataPresent(typeof(string)) && Operators.CompareString(Conversions.ToString(e.Data.GetData(typeof(string))), val.Text, false) == 0)
		{
			TextBox36.Text = val.Text;
		}
	}

	private void TextBox37_DragDrop(object sender, DragEventArgs e)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		ListViewItem val = new ListViewItem();
		val = ListView_可能BGM.SelectedItems[0];
		if (e.Data.GetDataPresent(typeof(string)) && Operators.CompareString(Conversions.ToString(e.Data.GetData(typeof(string))), val.Text, false) == 0)
		{
			TextBox37.Text = val.Text;
		}
	}

	private void TextBox38_DragDrop(object sender, DragEventArgs e)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		ListViewItem val = new ListViewItem();
		val = ListView_可能BGM.SelectedItems[0];
		if (e.Data.GetDataPresent(typeof(string)) && Operators.CompareString(Conversions.ToString(e.Data.GetData(typeof(string))), val.Text, false) == 0)
		{
			TextBox38.Text = val.Text;
		}
	}

	private void TextBox39_DragDrop(object sender, DragEventArgs e)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		ListViewItem val = new ListViewItem();
		val = ListView_可能BGM.SelectedItems[0];
		if (e.Data.GetDataPresent(typeof(string)) && Operators.CompareString(Conversions.ToString(e.Data.GetData(typeof(string))), val.Text, false) == 0)
		{
			TextBox39.Text = val.Text;
		}
	}

	private void TextBox40_DragDrop(object sender, DragEventArgs e)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		ListViewItem val = new ListViewItem();
		val = ListView_可能BGM.SelectedItems[0];
		if (e.Data.GetDataPresent(typeof(string)) && Operators.CompareString(Conversions.ToString(e.Data.GetData(typeof(string))), val.Text, false) == 0)
		{
			TextBox40.Text = val.Text;
		}
	}

	private void TextBox41_DragDrop(object sender, DragEventArgs e)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		ListViewItem val = new ListViewItem();
		val = ListView_可能BGM.SelectedItems[0];
		if (e.Data.GetDataPresent(typeof(string)) && Operators.CompareString(Conversions.ToString(e.Data.GetData(typeof(string))), val.Text, false) == 0)
		{
			TextBox41.Text = val.Text;
		}
	}

	private void TextBox42_DragDrop(object sender, DragEventArgs e)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		ListViewItem val = new ListViewItem();
		val = ListView_可能BGM.SelectedItems[0];
		if (e.Data.GetDataPresent(typeof(string)) && Operators.CompareString(Conversions.ToString(e.Data.GetData(typeof(string))), val.Text, false) == 0)
		{
			TextBox42.Text = val.Text;
		}
	}

	private void TextBox43_DragDrop(object sender, DragEventArgs e)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		ListViewItem val = new ListViewItem();
		val = ListView_可能BGM.SelectedItems[0];
		if (e.Data.GetDataPresent(typeof(string)) && Operators.CompareString(Conversions.ToString(e.Data.GetData(typeof(string))), val.Text, false) == 0)
		{
			TextBox43.Text = val.Text;
		}
	}

	private void TextBox44_DragDrop(object sender, DragEventArgs e)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		ListViewItem val = new ListViewItem();
		val = ListView_可能BGM.SelectedItems[0];
		if (e.Data.GetDataPresent(typeof(string)) && Operators.CompareString(Conversions.ToString(e.Data.GetData(typeof(string))), val.Text, false) == 0)
		{
			TextBox44.Text = val.Text;
		}
	}

	private void TextBox45_DragDrop(object sender, DragEventArgs e)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		ListViewItem val = new ListViewItem();
		val = ListView_可能BGM.SelectedItems[0];
		if (e.Data.GetDataPresent(typeof(string)) && Operators.CompareString(Conversions.ToString(e.Data.GetData(typeof(string))), val.Text, false) == 0)
		{
			TextBox45.Text = val.Text;
		}
	}

	private void TextBox46_DragDrop(object sender, DragEventArgs e)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		ListViewItem val = new ListViewItem();
		val = ListView_可能BGM.SelectedItems[0];
		if (e.Data.GetDataPresent(typeof(string)) && Operators.CompareString(Conversions.ToString(e.Data.GetData(typeof(string))), val.Text, false) == 0)
		{
			TextBox46.Text = val.Text;
		}
	}

	private void TextBox47_DragDrop(object sender, DragEventArgs e)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		ListViewItem val = new ListViewItem();
		val = ListView_可能BGM.SelectedItems[0];
		if (e.Data.GetDataPresent(typeof(string)) && Operators.CompareString(Conversions.ToString(e.Data.GetData(typeof(string))), val.Text, false) == 0)
		{
			TextBox47.Text = val.Text;
		}
	}

	private void TextBox48_DragDrop(object sender, DragEventArgs e)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		ListViewItem val = new ListViewItem();
		val = ListView_可能BGM.SelectedItems[0];
		if (e.Data.GetDataPresent(typeof(string)) && Operators.CompareString(Conversions.ToString(e.Data.GetData(typeof(string))), val.Text, false) == 0)
		{
			TextBox48.Text = val.Text;
		}
	}

	private void TextBox49_DragDrop(object sender, DragEventArgs e)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		ListViewItem val = new ListViewItem();
		val = ListView_可能BGM.SelectedItems[0];
		if (e.Data.GetDataPresent(typeof(string)) && Operators.CompareString(Conversions.ToString(e.Data.GetData(typeof(string))), val.Text, false) == 0)
		{
			TextBox49.Text = val.Text;
		}
	}

	private void TextBox50_DragDrop(object sender, DragEventArgs e)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		ListViewItem val = new ListViewItem();
		val = ListView_可能BGM.SelectedItems[0];
		if (e.Data.GetDataPresent(typeof(string)) && Operators.CompareString(Conversions.ToString(e.Data.GetData(typeof(string))), val.Text, false) == 0)
		{
			TextBox50.Text = val.Text;
		}
	}

	private void TextBox51_DragDrop(object sender, DragEventArgs e)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		ListViewItem val = new ListViewItem();
		val = ListView_可能BGM.SelectedItems[0];
		if (e.Data.GetDataPresent(typeof(string)) && Operators.CompareString(Conversions.ToString(e.Data.GetData(typeof(string))), val.Text, false) == 0)
		{
			TextBox51.Text = val.Text;
		}
	}

	private void TextBox52_DragDrop(object sender, DragEventArgs e)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		ListViewItem val = new ListViewItem();
		val = ListView_可能BGM.SelectedItems[0];
		if (e.Data.GetDataPresent(typeof(string)) && Operators.CompareString(Conversions.ToString(e.Data.GetData(typeof(string))), val.Text, false) == 0)
		{
			TextBox52.Text = val.Text;
		}
	}

	private void TextBox53_DragDrop(object sender, DragEventArgs e)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		ListViewItem val = new ListViewItem();
		val = ListView_可能BGM.SelectedItems[0];
		if (e.Data.GetDataPresent(typeof(string)) && Operators.CompareString(Conversions.ToString(e.Data.GetData(typeof(string))), val.Text, false) == 0)
		{
			TextBox53.Text = val.Text;
		}
	}

	private void TextBox54_DragDrop(object sender, DragEventArgs e)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		ListViewItem val = new ListViewItem();
		val = ListView_可能BGM.SelectedItems[0];
		if (e.Data.GetDataPresent(typeof(string)) && Operators.CompareString(Conversions.ToString(e.Data.GetData(typeof(string))), val.Text, false) == 0)
		{
			TextBox54.Text = val.Text;
		}
	}

	private void TextBox55_DragDrop(object sender, DragEventArgs e)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		ListViewItem val = new ListViewItem();
		val = ListView_可能BGM.SelectedItems[0];
		if (e.Data.GetDataPresent(typeof(string)) && Operators.CompareString(Conversions.ToString(e.Data.GetData(typeof(string))), val.Text, false) == 0)
		{
			TextBox55.Text = val.Text;
		}
	}

	private void TextBox56_DragDrop(object sender, DragEventArgs e)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		ListViewItem val = new ListViewItem();
		val = ListView_可能BGM.SelectedItems[0];
		if (e.Data.GetDataPresent(typeof(string)) && Operators.CompareString(Conversions.ToString(e.Data.GetData(typeof(string))), val.Text, false) == 0)
		{
			TextBox56.Text = val.Text;
		}
	}

	private void TextBox57_DragDrop(object sender, DragEventArgs e)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		ListViewItem val = new ListViewItem();
		val = ListView_可能BGM.SelectedItems[0];
		if (e.Data.GetDataPresent(typeof(string)) && Operators.CompareString(Conversions.ToString(e.Data.GetData(typeof(string))), val.Text, false) == 0)
		{
			TextBox57.Text = val.Text;
		}
	}

	private void TextBox58_DragDrop(object sender, DragEventArgs e)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		ListViewItem val = new ListViewItem();
		val = ListView_可能BGM.SelectedItems[0];
		if (e.Data.GetDataPresent(typeof(string)) && Operators.CompareString(Conversions.ToString(e.Data.GetData(typeof(string))), val.Text, false) == 0)
		{
			TextBox58.Text = val.Text;
		}
	}

	private void TextBox59_DragDrop(object sender, DragEventArgs e)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		ListViewItem val = new ListViewItem();
		val = ListView_可能BGM.SelectedItems[0];
		if (e.Data.GetDataPresent(typeof(string)) && Operators.CompareString(Conversions.ToString(e.Data.GetData(typeof(string))), val.Text, false) == 0)
		{
			TextBox59.Text = val.Text;
		}
	}

	private void TextBox60_DragDrop(object sender, DragEventArgs e)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		ListViewItem val = new ListViewItem();
		val = ListView_可能BGM.SelectedItems[0];
		if (e.Data.GetDataPresent(typeof(string)) && Operators.CompareString(Conversions.ToString(e.Data.GetData(typeof(string))), val.Text, false) == 0)
		{
			TextBox60.Text = val.Text;
		}
	}

	private void TextBox_GBS_タイトル_TextChanged(object sender, EventArgs e)
	{
		Encoding encoding = Encoding.GetEncoding("Shift_JIS");
		float num = (float)(Conversions.ToDouble(encoding.GetByteCount(TextBox_GBS_タイトル.Text).ToString()) / 2.0);
		曲名文字数.Text = "(" + Conversions.ToString(num) + "字)";
	}

	private void TextBox_GBS_作曲者_TextChanged(object sender, EventArgs e)
	{
		Encoding encoding = Encoding.GetEncoding("Shift_JIS");
		float num = (float)(Conversions.ToDouble(encoding.GetByteCount(TextBox_GBS_アーティスト.Text).ToString()) / 2.0);
		アーティスト文字数.Text = "(" + Conversions.ToString(num) + "字)";
	}

	private void TextBox_GBS_メーカー_TextChanged(object sender, EventArgs e)
	{
		Encoding encoding = Encoding.GetEncoding("Shift_JIS");
		float num = (float)(Conversions.ToDouble(encoding.GetByteCount(TextBox_GBS_コピーライト.Text).ToString()) / 2.0);
		コピーライト文字数.Text = "(" + Conversions.ToString(num) + "字)";
	}
}
