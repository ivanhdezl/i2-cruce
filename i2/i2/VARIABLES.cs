using System;
using System.ComponentModel;
using System.Data;
using System.Data.Common;
using System.Diagnostics;
using System.IO;
using System.Reflection;
using System.Runtime.CompilerServices;
using Microsoft.Office.Interop.Excel;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;
using MySql.Data.MySqlClient;

namespace i2;

[StandardModule]
internal sealed class VARIABLES
{
	public static string conn_string;

	public static object IP;

	public static object IPS;

	public static string contenido;

	public static string conte;

	public static string direccion;

	public static string dir;

	public static string Path;

	public static string Pat;

	public static string Phat;

	public static string PATHR;

	public static string carpeta;

	public static string edo;

	public static string contrdb;

	public static void CRUCES()
	{
		//IL_0301: Unknown result type (might be due to invalid IL or missing references)
		//IL_0619: Unknown result type (might be due to invalid IL or missing references)
		//IL_085e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a6c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c7a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0da1: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Expected O, but got Unknown
		//IL_063a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0641: Expected O, but got Unknown
		//IL_087f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0886: Expected O, but got Unknown
		//IL_0a8d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a94: Expected O, but got Unknown
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Expected O, but got Unknown
		//IL_0672: Unknown result type (might be due to invalid IL or missing references)
		//IL_0679: Expected O, but got Unknown
		//IL_08b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_08be: Expected O, but got Unknown
		//IL_0ac5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0acc: Expected O, but got Unknown
		//IL_033b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0342: Expected O, but got Unknown
		//IL_01db: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e2: Expected O, but got Unknown
		//IL_0122: Unknown result type (might be due to invalid IL or missing references)
		//IL_0129: Expected O, but got Unknown
		//IL_0373: Unknown result type (might be due to invalid IL or missing references)
		//IL_037a: Expected O, but got Unknown
		//IL_027f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0286: Expected O, but got Unknown
		if (!File.Exists(Pat))
		{
			return;
		}
		StreamReader streamReader = new StreamReader(Pat);
		Application val = (Application)new ApplicationClass();
		Workbook val2 = ((_Application)val).Workbooks.Add((object)Missing.Value);
		checked
		{
			try
			{
				Worksheet val3 = (Worksheet)((_Workbook)val2).Worksheets.Add((object)Missing.Value, (object)Missing.Value, (object)Missing.Value, (object)Missing.Value);
				Range usedRange = ((_Worksheet)val3).UsedRange;
				int num = 2;
				int num2 = 2;
				((_Application)val).Visible = true;
				usedRange[(object)"A1", (object)Missing.Value][(object)Missing.Value] = "NUMERO";
				usedRange[(object)("A" + Conversions.ToString(num2)), (object)Missing.Value].Select();
				while (streamReader.Peek() != -1)
				{
					usedRange[(object)("A" + Conversions.ToString(num2)), (object)Missing.Value][(object)Missing.Value] = Strings.Trim(streamReader.ReadLine());
					num2++;
				}
				streamReader.Close();
				usedRange[(object)("A1:A" + Conversions.ToString(num2)), (object)Missing.Value].Select();
				usedRange = (Range)((_Application)val).Selection;
				usedRange.NumberFormat = "0";
				usedRange.Columns.ColumnWidth = 20;
				usedRange.Sort((object)usedRange[(object)"A1", (object)Missing.Value], (XlSortOrder)1, (object)Missing.Value, (object)Missing.Value, (XlSortOrder)1, (object)Missing.Value, (XlSortOrder)1, (XlYesNoGuess)1, (object)1, (object)false, (XlSortOrientation)1, (XlSortMethod)1, (XlSortDataOption)0, (XlSortDataOption)0, (XlSortDataOption)0);
				usedRange[(object)"A1", (object)Missing.Value].Select();
				while (Strings.Len(RuntimeHelpers.GetObjectValue(usedRange[(object)("A" + Conversions.ToString(num)), (object)Missing.Value][(object)Missing.Value])) != 0)
				{
					object obj = Strings.Trim(Conversions.ToString(usedRange[(object)("A" + Conversions.ToString(num)), (object)Missing.Value][(object)Missing.Value]));
					int num3 = 0;
					MySqlConnection val4 = new MySqlConnection(conn_string);
					string text = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject((object)"SELECT COUNT(TEL) FROM AGENDA WHERE  TEL LIKE '%", obj), (object)"%"), (object)"' UNION ALL SELECT COUNT(ID_1) FROM FACTURAS WHERE  ID_1 LIKE  '"), (object)"%"), obj), (object)"%"), (object)"' UNION ALL SELECT COUNT(NI) FROM SABANAS WHERE  NI LIKE '"), (object)"%"), obj), (object)"%"), (object)"' UNION ALL SELECT COUNT(ID_2) FROM FACTURAS WHERE  ID_2 LIKE  '"), (object)"%"), obj), (object)"%"), (object)"'"));
					try
					{
						val4.Open();
						MySqlCommand val5 = new MySqlCommand(text, val4);
						val5.CommandType = CommandType.Text;
						MySqlDataReader val6 = val5.ExecuteReader();
						while (val6.Read())
						{
							num3 = (int)Math.Round((double)num3 + Conversion.Val(RuntimeHelpers.GetObjectValue(val6[0])));
						}
						((Component)(object)val5).Dispose();
						val6.Close();
						((DbDataReader)(object)val6).Dispose();
						val4.Close();
						((Component)(object)val4).Dispose();
					}
					catch (Exception ex)
					{
						ProjectData.SetProjectError(ex);
						Exception ex2 = ex;
						Interaction.MsgBox((object)("Se ha producido el siguiente error: " + ex2.Message), (MsgBoxStyle)16, (object)null);
						val4.Close();
						((Component)(object)val4).Dispose();
						ProjectData.ClearProjectError();
					}
					finally
					{
					}
					if (num3 > 1 && Operators.ConditionalCompareObjectNotEqual(obj, (object)"", false))
					{
						MySqlConnection val7 = new MySqlConnection(conn_string);
						string text2 = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject((object)"SELECT TEL,CONTACTO,FECHA,NC,NOC,MT,MODE,ORIGEN FROM AGENDA WHERE TEL LIKE '%", obj), (object)"%"), (object)"'"));
						try
						{
							val7.Open();
							MySqlCommand val8 = new MySqlCommand(text2, val7);
							val8.CommandType = CommandType.Text;
							MySqlDataReader val9 = val8.ExecuteReader();
							while (val9.Read())
							{
								object obj2;
								if (!File.Exists(Phat))
								{
									obj2 = File.CreateText(Phat);
									NewLateBinding.LateCall(obj2, (Type)null, "WriteLine", new object[1] { Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(val9[0], (object)'\t'), val9[1]), (object)'\t'), (object)""), (object)'\t'), (object)Strings.Format(RuntimeHelpers.GetObjectValue(val9[2]), "dd/MM/yyyy")), (object)'\t'), val9[4]), (object)'\t'), val9[3]), (object)'\t'), val9[5]), (object)'\t'), val9[6]), (object)'\t'), val9[7]) }, (string[])null, (Type[])null, (bool[])null, true);
								}
								else
								{
									obj2 = File.AppendText(Phat);
									NewLateBinding.LateCall(obj2, (Type)null, "WriteLine", new object[1] { Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(val9[0], (object)'\t'), val9[1]), (object)'\t'), (object)""), (object)'\t'), (object)Strings.Format(RuntimeHelpers.GetObjectValue(val9[2]), "dd/MM/yyyy")), (object)'\t'), val9[4]), (object)'\t'), val9[3]), (object)'\t'), val9[5]), (object)'\t'), val9[6]), (object)'\t'), val9[7]) }, (string[])null, (Type[])null, (bool[])null, true);
								}
								NewLateBinding.LateCall(obj2, (Type)null, "Close", new object[0], (string[])null, (Type[])null, (bool[])null, true);
							}
							((Component)(object)val8).Dispose();
							val9.Close();
							((DbDataReader)(object)val9).Dispose();
							val7.Close();
							((Component)(object)val7).Dispose();
						}
						catch (Exception ex3)
						{
							ProjectData.SetProjectError(ex3);
							Exception ex4 = ex3;
							Interaction.MsgBox((object)("Se ha producido el siguiente error: " + ex4.Message), (MsgBoxStyle)16, (object)null);
							val7.Close();
							((Component)(object)val7).Dispose();
							ProjectData.ClearProjectError();
						}
						finally
						{
						}
						MySqlConnection val10 = new MySqlConnection(conn_string);
						string text3 = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject((object)"SELECT NI,NO,NC,OF FROM SABANAS WHERE  NI LIKE '%", obj), (object)"%"), (object)"'"));
						try
						{
							val10.Open();
							MySqlCommand val11 = new MySqlCommand(text3, val10);
							val11.CommandType = CommandType.Text;
							MySqlDataReader val12 = val11.ExecuteReader();
							while (val12.Read())
							{
								object obj3;
								if (!File.Exists(Phat))
								{
									obj3 = File.CreateText(Phat);
									NewLateBinding.LateCall(obj3, (Type)null, "WriteLine", new object[1] { Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(val12[0], (object)'\t'), val12[1]), (object)'\t'), val12[2]), (object)'\t'), (object)""), (object)'\t'), val12[3]), (object)'\t'), (object)"SABANAS") }, (string[])null, (Type[])null, (bool[])null, true);
								}
								else
								{
									obj3 = File.AppendText(Phat);
									NewLateBinding.LateCall(obj3, (Type)null, "WriteLine", new object[1] { Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(val12[0], (object)'\t'), val12[1]), (object)'\t'), val12[2]), (object)'\t'), (object)""), (object)'\t'), val12[3]), (object)'\t'), (object)"SABANAS") }, (string[])null, (Type[])null, (bool[])null, true);
								}
								NewLateBinding.LateCall(obj3, (Type)null, "Close", new object[0], (string[])null, (Type[])null, (bool[])null, true);
							}
							((Component)(object)val11).Dispose();
							val12.Close();
							((DbDataReader)(object)val12).Dispose();
							val10.Close();
							((Component)(object)val10).Dispose();
						}
						catch (Exception ex5)
						{
							ProjectData.SetProjectError(ex5);
							Exception ex6 = ex5;
							Interaction.MsgBox((object)("Se ha producido el siguiente error: " + ex6.Message), (MsgBoxStyle)16, (object)null);
							val10.Close();
							((Component)(object)val10).Dispose();
							ProjectData.ClearProjectError();
						}
						finally
						{
						}
						MySqlConnection val13 = new MySqlConnection(conn_string);
						string text4 = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject((object)"SELECT ID_1,ID_2,ALIAS,FECHA,HORA,RESUMEN FROM FACTURAS WHERE ID_1 LIKE '%", obj), (object)"%"), (object)"'"));
						try
						{
							val13.Open();
							MySqlCommand val14 = new MySqlCommand(text4, val13);
							val14.CommandType = CommandType.Text;
							MySqlDataReader val15 = val14.ExecuteReader();
							while (val15.Read())
							{
								int i = 0;
								string text5 = "";
								for (; i <= 5; i++)
								{
									text5 = (Information.IsDBNull(RuntimeHelpers.GetObjectValue(val15[i])) ? (text5 + "\t") : (i switch
									{
										3 => text5 + Strings.Format(RuntimeHelpers.GetObjectValue(val15[i]), "dd/MM/yyyy") + "\t", 
										4 => text5 + val15[i].ToString() + "\t", 
										_ => Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject((object)text5, val15[i]), (object)'\t')), 
									}));
								}
								object obj4;
								if (!File.Exists(Phat))
								{
									obj4 = File.CreateText(Phat);
									NewLateBinding.LateCall(obj4, (Type)null, "WriteLine", new object[1] { text5 + "FACTURAS IND_1" }, (string[])null, (Type[])null, (bool[])null, true);
								}
								else
								{
									obj4 = File.AppendText(Phat);
									NewLateBinding.LateCall(obj4, (Type)null, "WriteLine", new object[1] { text5 + "FACTURAS IND_1" }, (string[])null, (Type[])null, (bool[])null, true);
								}
								NewLateBinding.LateCall(obj4, (Type)null, "Close", new object[0], (string[])null, (Type[])null, (bool[])null, true);
							}
							((Component)(object)val14).Dispose();
							val15.Close();
							((DbDataReader)(object)val15).Dispose();
							val13.Close();
							((Component)(object)val13).Dispose();
						}
						catch (Exception ex7)
						{
							ProjectData.SetProjectError(ex7);
							Exception ex8 = ex7;
							Interaction.MsgBox((object)("Se ha producido el siguiente error: " + ex8.Message), (MsgBoxStyle)16, (object)null);
							val13.Close();
							((Component)(object)val13).Dispose();
							ProjectData.ClearProjectError();
						}
						finally
						{
						}
						MySqlConnection val16 = new MySqlConnection(conn_string);
						string text6 = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject((object)"SELECT ID_2,ID_1,ALIAS,FECHA,HORA,RESUMEN FROM FACTURAS WHERE ID_2 LIKE '%", obj), (object)"%"), (object)"'"));
						try
						{
							val16.Open();
							MySqlCommand val17 = new MySqlCommand(text6, val16);
							val17.CommandType = CommandType.Text;
							MySqlDataReader val18 = val17.ExecuteReader();
							while (val18.Read())
							{
								int j = 0;
								string text7 = "";
								for (; j <= 5; j++)
								{
									text7 = (Information.IsDBNull(RuntimeHelpers.GetObjectValue(val18[j])) ? (text7 + "\t") : (j switch
									{
										3 => text7 + Strings.Format(RuntimeHelpers.GetObjectValue(val18[j]), "dd/MM/yyyy") + "\t", 
										4 => text7 + val18[j].ToString() + "\t", 
										_ => Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject((object)text7, val18[j]), (object)'\t')), 
									}));
								}
								object obj5;
								if (!File.Exists(Phat))
								{
									obj5 = File.CreateText(Phat);
									NewLateBinding.LateCall(obj5, (Type)null, "WriteLine", new object[1] { text7 + "FACTURAS IND_2" }, (string[])null, (Type[])null, (bool[])null, true);
								}
								else
								{
									obj5 = File.AppendText(Phat);
									NewLateBinding.LateCall(obj5, (Type)null, "WriteLine", new object[1] { text7 + "FACTURAS IND_2" }, (string[])null, (Type[])null, (bool[])null, true);
								}
								NewLateBinding.LateCall(obj5, (Type)null, "Close", new object[0], (string[])null, (Type[])null, (bool[])null, true);
							}
							((Component)(object)val17).Dispose();
							val18.Close();
							((DbDataReader)(object)val18).Dispose();
							val16.Close();
							((Component)(object)val16).Dispose();
						}
						catch (Exception ex9)
						{
							ProjectData.SetProjectError(ex9);
							Exception ex10 = ex9;
							Interaction.MsgBox((object)("Se ha producido el siguiente error: " + ex10.Message), (MsgBoxStyle)16, (object)null);
							val16.Close();
							((Component)(object)val16).Dispose();
							ProjectData.ClearProjectError();
						}
						finally
						{
						}
					}
					usedRange.AutoFilter((object)1, RuntimeHelpers.GetObjectValue(usedRange[(object)("A" + Conversions.ToString(num)), (object)Missing.Value][(object)Missing.Value]), (XlAutoFilterOperator)1, (object)Missing.Value, (object)Missing.Value);
					num = Conversions.ToInteger(Conversions.ToString(usedRange[(object)"A1", (object)Missing.Value][(XlDirection)(-4121)].Row + 1));
					usedRange[(object)("A" + Conversions.ToString(num)), (object)Missing.Value].Select();
				}
				((_Workbook)val2).Close((object)false, (object)Missing.Value, (object)Missing.Value);
				val2 = null;
				((_Application)val).Quit();
				val = null;
			}
			catch (Exception ex11)
			{
				ProjectData.SetProjectError(ex11);
				Exception ex12 = ex11;
				Interaction.MsgBox((object)("Se ha producido el siguiente error: " + ex12.Message), (MsgBoxStyle)16, (object)null);
				((_Workbook)val2).Close((object)false, (object)Missing.Value, (object)Missing.Value);
				val2 = null;
				((_Application)val).Quit();
				val = null;
				CERRAREXCEL();
				ProjectData.ClearProjectError();
			}
			finally
			{
			}
		}
	}

	public static void CERRAREXCEL()
	{
		Process[] processesByName = Process.GetProcessesByName("EXCEL");
		Process[] array = processesByName;
		foreach (Process process in array)
		{
			if (DateTime.Compare(process.StartTime, DateTime.Now.Date) >= 0)
			{
				process.Kill();
			}
		}
	}

	public static void ABONADOS()
	{
		int num = Strings.Len(contenido);
		if (num > 105)
		{
			contenido = contenido.Substring(0, 105);
			num = 105;
		}
		int num2 = 1;
		int num3 = 0;
		int num4 = num;
		int num5 = 1;
		checked
		{
			while (num2 <= num)
			{
				if (num3 >= 20 && Operators.CompareString(contenido.Substring(num3 - 1, 1), " ", false) == 0)
				{
					direccion = direccion + contenido.Substring(0, num3) + "\t";
					num4 -= num3;
					contenido = contenido.Substring(num3, num4);
					num3 = 0;
					num5++;
				}
				num2++;
				num3++;
			}
			if (Strings.Len(contenido) >= 0)
			{
				num5++;
				direccion += contenido.Substring(0, num3);
			}
			switch (num5)
			{
			case 1:
				direccion += "\t \t \t \t \t \t ";
				break;
			case 2:
				direccion += "\t \t \t \t \t ";
				break;
			case 3:
				direccion += "\t \t \t \t ";
				break;
			case 4:
				direccion += "\t \t \t ";
				break;
			case 5:
				direccion += "\t \t ";
				break;
			case 6:
				direccion += "\t ";
				break;
			case 7:
				direccion = direccion;
				break;
			}
		}
	}

	public static void ABONADO()
	{
		int num = Strings.Len(conte);
		if (num > 105)
		{
			conte = conte.Substring(0, 105);
			num = 105;
		}
		int num2 = 1;
		int num3 = 0;
		int num4 = num;
		int num5 = 1;
		checked
		{
			while (num2 <= num)
			{
				if (num3 >= 20 && Operators.CompareString(conte.Substring(num3 - 1, 1), " ", false) == 0)
				{
					dir = dir + conte.Substring(0, num3) + "\t";
					num4 -= num3;
					conte = conte.Substring(num3, num4);
					num3 = 0;
					num5++;
				}
				num2++;
				num3++;
			}
			if (Strings.Len(conte) >= 0)
			{
				num5++;
				dir += conte.Substring(0, num3);
			}
			switch (num5)
			{
			case 1:
				dir += "\t \t \t \t \t \t ";
				break;
			case 2:
				dir += "\t \t \t \t \t ";
				break;
			case 3:
				dir += "\t \t \t \t ";
				break;
			case 4:
				dir += "\t \t \t ";
				break;
			case 5:
				dir += "\t \t ";
				break;
			case 6:
				dir += "\t ";
				break;
			case 7:
				dir = dir;
				break;
			}
		}
	}

	public static void CRUCESRDB()
	{
		//IL_027a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0462: Unknown result type (might be due to invalid IL or missing references)
		//IL_0589: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Expected O, but got Unknown
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Expected O, but got Unknown
		//IL_02a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_02aa: Expected O, but got Unknown
		//IL_02d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d8: Expected O, but got Unknown
		//IL_01ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d1: Expected O, but got Unknown
		//IL_011d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0124: Expected O, but got Unknown
		//IL_01f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ff: Expected O, but got Unknown
		if (!File.Exists(carpeta))
		{
			return;
		}
		StreamReader streamReader = new StreamReader(carpeta);
		Application val = (Application)new ApplicationClass();
		Workbook val2 = ((_Application)val).Workbooks.Add((object)Missing.Value);
		checked
		{
			try
			{
				Worksheet val3 = (Worksheet)((_Workbook)val2).Worksheets.Add((object)Missing.Value, (object)Missing.Value, (object)Missing.Value, (object)Missing.Value);
				Range usedRange = ((_Worksheet)val3).UsedRange;
				int num = 2;
				int num2 = 2;
				((_Application)val).Visible = true;
				usedRange[(object)"A1", (object)Missing.Value][(object)Missing.Value] = "RDB";
				usedRange[(object)("A" + Conversions.ToString(num2)), (object)Missing.Value].Select();
				while (streamReader.Peek() != -1)
				{
					usedRange[(object)("A" + Conversions.ToString(num2)), (object)Missing.Value][(object)Missing.Value] = streamReader.ReadLine();
					num2++;
				}
				streamReader.Close();
				usedRange[(object)("A1:A" + Conversions.ToString(num2)), (object)Missing.Value].Select();
				usedRange = (Range)((_Application)val).Selection;
				usedRange.Columns.ColumnWidth = 20;
				usedRange.Sort((object)usedRange[(object)"A1", (object)Missing.Value], (XlSortOrder)1, (object)Missing.Value, (object)Missing.Value, (XlSortOrder)1, (object)Missing.Value, (XlSortOrder)1, (XlYesNoGuess)1, (object)1, (object)false, (XlSortOrientation)1, (XlSortMethod)1, (XlSortDataOption)0, (XlSortDataOption)0, (XlSortDataOption)0);
				usedRange[(object)"A1", (object)Missing.Value].Select();
				while (Strings.Len(RuntimeHelpers.GetObjectValue(usedRange[(object)("A" + Conversions.ToString(num)), (object)Missing.Value][(object)Missing.Value])) != 0)
				{
					object obj = Strings.Trim(Conversions.ToString(usedRange[(object)("A" + Conversions.ToString(num)), (object)Missing.Value][(object)Missing.Value]));
					int num3 = 0;
					MySqlConnection val4 = new MySqlConnection(conn_string);
					string text = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject((object)"SELECT COUNT(RD) FROM CRDB WHERE  RD LIKE '", obj), (object)"'"));
					try
					{
						val4.Open();
						MySqlCommand val5 = new MySqlCommand(text, val4);
						val5.CommandType = CommandType.Text;
						MySqlDataReader val6 = val5.ExecuteReader();
						while (val6.Read())
						{
							num3 = (int)Math.Round((double)num3 + Conversion.Val(RuntimeHelpers.GetObjectValue(val6[0])));
						}
						((Component)(object)val5).Dispose();
						val6.Close();
						((DbDataReader)(object)val6).Dispose();
						val4.Close();
						((Component)(object)val4).Dispose();
					}
					catch (Exception ex)
					{
						ProjectData.SetProjectError(ex);
						Exception ex2 = ex;
						Interaction.MsgBox((object)("Se ha producido el siguiente error: " + ex2.Message), (MsgBoxStyle)16, (object)null);
						val4.Close();
						((Component)(object)val4).Dispose();
						ProjectData.ClearProjectError();
					}
					finally
					{
					}
					if (num3 > 1)
					{
						MySqlConnection val7 = new MySqlConnection(conn_string);
						string text2 = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject((object)"SELECT * FROM CRDB WHERE RD LIKE '", obj), (object)"'"));
						try
						{
							val7.Open();
							MySqlCommand val8 = new MySqlCommand(text2, val7);
							val8.CommandType = CommandType.Text;
							MySqlDataReader val9 = val8.ExecuteReader();
							while (val9.Read())
							{
								object obj2;
								if (!File.Exists(PATHR))
								{
									obj2 = File.CreateText(PATHR);
									NewLateBinding.LateCall(obj2, (Type)null, "WriteLine", new object[1] { Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(val9[3], (object)'\t'), val9[0]), (object)'\t'), val9[1]), (object)'\t'), val9[2]) }, (string[])null, (Type[])null, (bool[])null, true);
								}
								else
								{
									obj2 = File.AppendText(PATHR);
									NewLateBinding.LateCall(obj2, (Type)null, "WriteLine", new object[1] { Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(val9[3], (object)'\t'), val9[0]), (object)'\t'), val9[1]), (object)'\t'), val9[2]) }, (string[])null, (Type[])null, (bool[])null, true);
								}
								NewLateBinding.LateCall(obj2, (Type)null, "Close", new object[0], (string[])null, (Type[])null, (bool[])null, true);
							}
							((Component)(object)val8).Dispose();
							val9.Close();
							((DbDataReader)(object)val9).Dispose();
							val7.Close();
							((Component)(object)val7).Dispose();
						}
						catch (Exception ex3)
						{
							ProjectData.SetProjectError(ex3);
							Exception ex4 = ex3;
							Interaction.MsgBox((object)("Se ha producido el siguiente error: " + ex4.Message), (MsgBoxStyle)16, (object)null);
							val7.Close();
							((Component)(object)val7).Dispose();
							ProjectData.ClearProjectError();
						}
						finally
						{
						}
					}
					usedRange.AutoFilter((object)1, RuntimeHelpers.GetObjectValue(usedRange[(object)("A" + Conversions.ToString(num)), (object)Missing.Value][(object)Missing.Value]), (XlAutoFilterOperator)1, (object)Missing.Value, (object)Missing.Value);
					num = Conversions.ToInteger(Conversions.ToString(usedRange[(object)"A1", (object)Missing.Value][(XlDirection)(-4121)].Row + 1));
					usedRange[(object)("A" + Conversions.ToString(num)), (object)Missing.Value].Select();
				}
				((_Workbook)val2).Close((object)false, (object)Missing.Value, (object)Missing.Value);
				val2 = null;
				((_Application)val).Quit();
				val = null;
			}
			catch (Exception ex5)
			{
				ProjectData.SetProjectError(ex5);
				Exception ex6 = ex5;
				Interaction.MsgBox((object)("Se ha producido el siguiente error: " + ex6.Message), (MsgBoxStyle)16, (object)null);
				((_Workbook)val2).Close((object)false, (object)Missing.Value, (object)Missing.Value);
				val2 = null;
				((_Application)val).Quit();
				val = null;
				CERRAREXCEL();
				ProjectData.ClearProjectError();
			}
			finally
			{
			}
		}
	}
}
