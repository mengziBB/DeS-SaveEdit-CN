Imports DeSEditor.PS3FileSystem
Imports System.IO

Public Class DeS
    Public Shared bigendian As Boolean = True
    Public Shared encrypted As Boolean = False

    Public Shared bytes() As Byte
    Public Shared folder
    Public Shared filename
    Public Shared modified = False
    Public Shared manager As Ps3SaveManager
    Public Shared file As Ps3File
    Public Shared SecureID() As Byte = {&H1, &H23, &H45, &H67, &H89, &HAB, &HCD, &HEF, &HFE, &HDC, &HBA, &H98, &H76, &H54, &H32, &H10}

    Public Shared cllHairstyles() As UInteger
    Public Shared cllRings() As UInteger
    Public Shared cllWeapons() As UInteger
    Public Shared cllArmor() As UInteger
    Public Shared cllStartClass() As UInteger
    Public Shared cllItems() As UInteger
    Public Shared cllSpells() As UInteger
    Public Shared cllSpellStatus() As String

    Public Class WarpAreas
        Public Property name As String
        Public Property world As Integer
        Public Property block As Integer
        Public Property x As Single
        Public Property y As Single
        Public Property z As Single
        Public Property rot As Single

    End Class

    Public Shared cllWarps As New List(Of WarpAreas)

    Public Shared inventory(,) As UInteger

    Shared Sub BytesToFile(name As String, b As Byte())
        If encrypted Then
            Dim f As Ps3File = manager.Files.FirstOrDefault(Function(t) t.PFDEntry.file_name = name)
            f.Encrypt(b)
            manager.ReBuildChanges()
        Else
            IO.File.WriteAllBytes(folder + "\" + name, b)
        End If
    End Sub
    Shared Function FileToBytes(name As String) As Byte()
        If encrypted Then
            file = manager.Files.FirstOrDefault(Function(t) t.PFDEntry.file_name = name)
            Return file.DecryptToBytes
        Else
            Return IO.File.ReadAllBytes(folder + "\" + name)
        End If
    End Function


    Private Function RInt16(start) As Int16
        Dim ba(1) As Byte
        Array.Copy(bytes, start, ba, 0, 2)
        If bigendian Then Array.Reverse(ba)

        Return BitConverter.ToInt16(ba, 0)
    End Function
    Private Function RInt32(start) As Int32
        Dim ba(3) As Byte
        Array.Copy(bytes, start, ba, 0, 4)
        If bigendian Then Array.Reverse(ba)

        Return BitConverter.ToInt32(ba, 0)
    End Function
    Private Function RUInt16(start) As UInt16
        Dim ba(1) As Byte
        Array.Copy(bytes, start, ba, 0, 2)
        If bigendian Then Array.Reverse(ba)

        Return BitConverter.ToUInt16(ba, 0)
    End Function
    Private Function RUInt32(start) As UInteger
        Dim ba(3) As Byte
        Array.Copy(bytes, start, ba, 0, 4)
        If bigendian Then Array.Reverse(ba)

        Return BitConverter.ToUInt32(ba, 0)
    End Function

    Private Function RSingle(start) As Single
        Dim ba(3) As Byte
        Array.Copy(bytes, start, ba, 0, 4)
        If bigendian Then Array.Reverse(ba)

        Return BitConverter.ToSingle(ba, 0)
    End Function
    Private Function RUniStr(ByVal loc As UInteger, ByVal len As UInteger) As String
        '读取 UCS-2（每字符 2 字节）字符串，支持中文名字
        Dim buildstr As String = ""

        For i As UInteger = 0 To len - 1
            Dim code As Integer = bytes(loc + i * 2) + bytes(loc + i * 2 + 1) * 256
            If code = 0 Then Exit For
            buildstr = buildstr & Microsoft.VisualBasic.ChrW(code)
        Next
        Return buildstr
    End Function








    Private Sub WBytes(ByVal loc As UInteger, ByVal byt As Byte())
        Array.Copy(byt, 0, bytes, loc, byt.Length)
    End Sub
    Private Sub WInt8(ByVal loc As UInteger, ByVal val As SByte)
        bytes(loc) = val
    End Sub
    Private Sub WInt16(ByVal loc As UInteger, ByVal val As Int16)
        Dim ba(1) As Byte
        ba = BitConverter.GetBytes(val)
        If bigendian Then Array.Reverse(ba)
        WBytes(loc, ba)
    End Sub
    Private Sub WInt32(ByVal loc As UInteger, ByVal val As Int32)
        Dim ba(3) As Byte
        ba = BitConverter.GetBytes(val)
        If bigendian Then Array.Reverse(ba)
        WBytes(loc, ba)
    End Sub
    Private Sub WUInt8(ByVal loc As UInteger, ByVal val As Byte)
        bytes(loc) = val
    End Sub
    Private Sub WUInt16(ByVal loc As UInteger, ByVal val As UInt16)
        Dim ba(1) As Byte
        ba = BitConverter.GetBytes(val)
        If bigendian Then Array.Reverse(ba)
        WBytes(loc, ba)
    End Sub
    Private Sub WUInt32(ByVal loc As UInteger, ByVal val As UInt32)
        Dim ba(3) As Byte
        ba = BitConverter.GetBytes(val)
        If bigendian Then Array.Reverse(ba)
        WBytes(loc, ba)
    End Sub
    Private Sub WSingle(ByVal loc As UInteger, ByVal val As Single)
        Dim ba(3) As Byte
        ba = BitConverter.GetBytes(val)
        If bigendian Then Array.Reverse(ba)
        WBytes(loc, ba)
    End Sub




    Private Function OneByteAnd(ByVal loc As UInteger, ByVal cmp As UInteger) As Boolean
        Dim val As Byte
        val = bytes(loc)
        Dim ret As Boolean
        ret = (val And cmp) > 0
        Return ret
    End Function


    Private Sub btnDeSOpen_Click(sender As System.Object, e As System.EventArgs) Handles btnDeSOpen.Click

        If Not txtDeSFolder.Text.EndsWith("\") Then
            txtDeSFolder.Text = txtDeSFolder.Text + "\"
        End If
        Try
            filename = "PARAM.SFO"
            bytes = System.IO.File.ReadAllBytes(txtDeSFolder.Text & filename)

            txtProfNum.Text = bytes(&H570)

            cmbLocations.SelectedIndex = 0

            If IO.File.Exists(folder + "\PARAM.PFD") Then
                encrypted = True
                manager = New Ps3SaveManager(txtDeSFolder.Text, SecureID)
            Else
                encrypted = False
            End If

            Dim saveslot = nmbSaveNum.Value



            If saveslot = 1 Then
                If Not IO.File.Exists(txtDeSFolder.Text & "1USER.DAT") Then txtF1.Text = "USER.DAT"
                If Not IO.File.Exists(txtDeSFolder.Text & "2USER.DAT") Then txtF1.Text = "1USER.DAT"
                If Not IO.File.Exists(txtDeSFolder.Text & "USER.DAT") Then txtF1.Text = "2USER.DAT"
            Else
                saveslot = saveslot - 1
                If Not IO.File.Exists(txtDeSFolder.Text & "0" & saveslot & "USER.DAT") Then txtF1.Text = "20" & saveslot & "USER.DAT"
                If Not IO.File.Exists(txtDeSFolder.Text & "10" & saveslot & "USER.DAT") Then txtF1.Text = "0" & saveslot & "USER.DAT"
                If Not IO.File.Exists(txtDeSFolder.Text & "20" & saveslot & "USER.DAT") Then txtF1.Text = "10" & saveslot & "USER.DAT"
            End If



            If Not IO.File.Exists(txtDeSFolder.Text & "04USER.DAT") Then txtF2.Text = "204USER.DAT"
            If Not IO.File.Exists(txtDeSFolder.Text & "104USER.DAT") Then txtF2.Text = "04USER.DAT"
            If Not IO.File.Exists(txtDeSFolder.Text & "204USER.DAT") Then txtF2.Text = "104USER.DAT"

            filename = txtF1.Text
            bytes = FileToBytes(filename)

            If RInt32(&H170) = 0 Then MsgBox("读到意外的全零数据：角色已被删除，还是误判？")

            txtWorld.Text = Convert.ToUInt16(bytes(&H4))
            txtBlock.Text = Convert.ToUInt16(bytes(&H5))

            Dim posOffset As UInteger = 0
            posOffset = RInt16(&H21AE1)

            txtXpos.Text = RSingle(&H21AE3 + posOffset)
            txtYpos.Text = RSingle(&H21AE3 + posOffset + 4)
            txtZpos.Text = RSingle(&H21AE3 + posOffset + 8)
            txtRot.Text = RSingle(&H21AE3 + posOffset + &H14)

            txtCurrHP.Text = RInt32(&H50)
            txtMaxHP.Text = RInt32(&H58)
            txtCurrMP.Text = RInt32(&H5C)
            txtMaxMP.Text = RInt32(&H64)
            txtCurrStam.Text = RInt32(&H6C)
            txtMaxStam.Text = RInt32(&H74)
            txtVit.Text = RInt32(&H80)
            txtInt.Text = RInt32(&H88)
            txtEnd.Text = RInt32(&H90)
            txtStr.Text = RInt32(&H98)
            txtDex.Text = RInt32(&HA0)
            txtMagic.Text = RInt32(&HA8)
            txtFaith.Text = RInt32(&HB0)
            txtLuck.Text = RInt32(&HB8)
            txtSouls.Text = RInt32(&HBC)
            txtSoulMem.Text = RInt32(&HC8)
            txtLevelsPurchased.Text = RInt32(&HCC)


            txtPhantomType.Text = bytes(&HD3)
            txtName.Text = RUniStr(&HD5, &H11)

            cmbGender.SelectedIndex = bytes(&HF6)

            cmbStartClass.SelectedIndex = bytes(&HFB)

            cmbLeftHand1.SelectedIndex = Array.IndexOf(cllWeapons, RUInt32(&H28C))
            cmbRightHand1.SelectedIndex = Array.IndexOf(cllWeapons, RUInt32(&H290))
            cmbLeftHand2.SelectedIndex = Array.IndexOf(cllWeapons, RUInt32(&H294))
            cmbRightHand2.SelectedIndex = Array.IndexOf(cllWeapons, RUInt32(&H298))

            cmbArrows.SelectedIndex = Array.IndexOf(cllWeapons, RUInt32(&H29C))
            cmbBolts.SelectedIndex = Array.IndexOf(cllWeapons, RUInt32(&H2A0))

            cmbHelmet.SelectedIndex = Array.IndexOf(cllArmor, RUInt32(&H2A4))
            cmbChest.SelectedIndex = Array.IndexOf(cllArmor, RUInt32(&H2A8))
            cmbGauntlets.SelectedIndex = Array.IndexOf(cllArmor, RUInt32(&H2AC))
            cmbLeggings.SelectedIndex = Array.IndexOf(cllArmor, RUInt32(&H2B0))
            cmbHairstyle.SelectedIndex = Array.IndexOf(cllHairstyles, RUInt32(&H2B4))

            cmbRing1.SelectedIndex = Array.IndexOf(cllRings, RUInt32(&H2B8))
            cmbRing2.SelectedIndex = Array.IndexOf(cllRings, RUInt32(&H2BC))

            cmbQuickSlot1.SelectedIndex = Array.IndexOf(cllItems, RUInt32(&H2C0))
            cmbQuickSlot2.SelectedIndex = Array.IndexOf(cllItems, RUInt32(&H2C4))
            cmbQuickSlot3.SelectedIndex = Array.IndexOf(cllItems, RUInt32(&H2C8))
            cmbQuickSlot4.SelectedIndex = Array.IndexOf(cllItems, RUInt32(&H2CC))
            cmbQuickSlot5.SelectedIndex = Array.IndexOf(cllItems, RUInt32(&H2D0))


            Dim invCount As UInteger = RUInt32(&H2D4)
            ReDim inventory(invCount, 8)

            dgvWeapons.Rows.Clear()
            dgvArmor.Rows.Clear()
            dgvRings.Rows.Clear()
            dgvGoods.Rows.Clear()
            dgvSpells.Rows.Clear()

            Dim i As UInteger
            Dim Type As Integer
            Dim ItemID As UInteger
            Dim ItemCount As UInteger
            Dim Idx1 As UInt16
            Dim Misc1 As UInteger
            Dim Idx2 As UInt16
            Dim Misc2 As UInteger
            Dim Durability As UInteger

            Dim offset = -&H20
            For i = 0 To invCount - 1
                Type = -1

                While (Type = -1)
                    offset += &H20
                    Type = RInt32(&H2DC + offset)
                End While


                ItemID = RUInt32(&H2E0 + offset)
                ItemCount = RUInt32(&H2E4 + offset)
                Idx1 = RUInt32(&H2E8 + offset)    'Array index
                Misc1 = RUInt16(&H2EC + offset)
                Idx2 = RUInt16(&H2EE + offset)    'Display index
                Misc2 = RUInt32(&H2F0 + offset)
                Durability = RUInt32(&H10364 + Idx1 * 8)

                Select Case Type
                    Case 0
                        dgvWeapons.Rows.Add(cmbLeftHand1.Items(Array.IndexOf(cllWeapons, ItemID)), ItemCount, Idx1, Misc1, Idx2, Misc2, Durability)
                    Case &H10000000
                        dgvArmor.Rows.Add(cmbChest.Items(Array.IndexOf(cllArmor, ItemID)), ItemCount, Idx1, Misc1, Idx2, Misc2, Durability)
                    Case &H20000000
                        dgvRings.Rows.Add(cmbRing1.Items(Array.IndexOf(cllRings, ItemID)), ItemCount, Idx1, Misc1, Idx2, Misc2, Durability)
                    Case &H40000000
                        dgvGoods.Rows.Add(cmbQuickSlot1.Items(Array.IndexOf(cllItems, ItemID)), ItemCount, Idx1, Misc1, Idx2, Misc2, Durability)
                End Select
            Next

            txtSpellSlots.Text = RUInt32(&H102E0)
            txtMiracleSlots.Text = RUInt32(&H1030C)

            txtHairR.Text = Math.Round(Val(RSingle(&H14368)), 3)
            txtHairG.Text = Math.Round(Val(RSingle(&H1436C)), 3)
            txtHairB.Text = Math.Round(Val(RSingle(&H14370)), 3)

            Dim spellCount As UInteger = RUInt32(&H143E8)
            Dim spellStatus As UInteger
            Dim spellID As UInteger


            For i = 0 To spellCount - 1
                spellStatus = RUInt32(&H143EC + i * &H10)
                spellID = RUInt32(&H143F0 + i * &H10)
                Misc1 = RUInt32(&H143F4 + i * &H10)
                Misc2 = RUInt32(&H143F8 + i * &H10)

                dgvSpells.Rows.Add(cmbSpellSlot1.Items(Array.IndexOf(cllSpells, spellID)), cllSpellStatus(spellStatus), Misc1, Misc2)
            Next

            txtCharTendency.Text = RSingle(&H1EBF0)
            txtNexusTendency.Text = RSingle(&H1EBF8)
            txtW1Tendency.Text = RSingle(&H1EC00)
            txtW2Tendency.Text = RSingle(&H1EC20)
            txtW3Tendency.Text = RSingle(&H1EC10)
            txtW4Tendency.Text = RSingle(&H1EC08)
            txtW5Tendency.Text = RSingle(&H1EC18)

            txtClearCount.Text = bytes(&H1EC58)

            chkArchSealed.Checked = Not OneByteAnd(&H1F965, &H40)

            chkEdWorking.Checked = OneByteAnd(&H1FD55, &H4)
            chkEdHostile.Checked = OneByteAnd(&H1FD55, &H8)
            chkEdDead.Checked = OneByteAnd(&H1FD55, &H10)

            chkThomasFriendly.Checked = OneByteAnd(&H1FD75, &H40)
            chkThomasHostile.Checked = OneByteAnd(&H1FD75, &H80)
            chkThomasDead.Checked = OneByteAnd(&H1FD76, &H1)

            chkBoldwinFriendly.Checked = OneByteAnd(&H1FD81, &H1)
            chkBoldwinHostile.Checked = OneByteAnd(&H1FD81, &H2)
            chkBoldwinDead.Checked = OneByteAnd(&H1FD81, &H4)

        Catch ex As Exception
            MsgBox("打开存档失败。可能你或我做了些蠢事……" & ex.Message)
        End Try

    End Sub
    Private Sub btnDeSSave_Click(sender As System.Object, e As System.EventArgs) Handles btnDeSSave.Click

        Try
            filename = "PARAM.SFO"
            bytes = System.IO.File.ReadAllBytes(txtDeSFolder.Text & "\" & filename)
            bytes(&H570) = Val(txtProfNum.Text)
            System.IO.File.WriteAllBytes(txtDeSFolder.Text & "\" & filename, bytes)


            filename = txtF1.Text
            bytes = FileToBytes(filename)

            bytes(&H4) = Val(txtWorld.Text)
            bytes(&H5) = Val(txtBlock.Text)

            bytes(&H6) = 0
            bytes(&H7) = 0

            Dim posOffset As UInteger = 0
            posOffset = RInt16(&H21AE1)

            WSingle(&H21AE3 + posOffset, Val(txtXpos.Text))
            WSingle(&H21AE3 + posOffset + 4, Val(txtYpos.Text))
            WSingle(&H21AE3 + posOffset + 8, Val(txtZpos.Text))
            WSingle(&H21AE3 + posOffset + &H14, Val(txtRot.Text))

            WInt32(&H50, Val(txtCurrHP.Text))
            WInt32(&H58, Val(txtMaxHP.Text))
            WInt32(&H5C, Val(txtCurrMP.Text))
            WInt32(&H64, Val(txtMaxMP.Text))
            WInt32(&H6C, Val(txtCurrStam.Text))
            WInt32(&H74, Val(txtMaxStam.Text))

            WInt32(&H7C, Val(txtVit.Text))
            WInt32(&H80, Val(txtVit.Text))
            WInt32(&H84, Val(txtInt.Text))
            WInt32(&H88, Val(txtInt.Text))
            WInt32(&H8C, Val(txtEnd.Text))
            WInt32(&H90, Val(txtEnd.Text))
            WInt32(&H94, Val(txtStr.Text))
            WInt32(&H98, Val(txtStr.Text))
            WInt32(&H9C, Val(txtDex.Text))
            WInt32(&HA0, Val(txtDex.Text))
            WInt32(&HA4, Val(txtMagic.Text))
            WInt32(&HA8, Val(txtMagic.Text))
            WInt32(&HAC, Val(txtFaith.Text))
            WInt32(&HB0, Val(txtFaith.Text))
            WInt32(&HB4, Val(txtLuck.Text))
            WInt32(&HB8, Val(txtLuck.Text))

            WInt32(&HBC, Val(txtSouls.Text))
            WInt32(&HC8, Val(txtSoulMem.Text))

            WInt32(&HCC, Val(txtLevelsPurchased.Text))

            bytes(&HD3) = Val(txtPhantomType.Text)
            For i = 0 To &H10
                If i < txtName.Text.Length Then
                    Dim code As Integer = Microsoft.VisualBasic.AscW(txtName.Text(i))
                    If code < 0 Then code = code + 65536
                    bytes(&HD5 + i * 2) = code And &HFF
                    bytes(&HD5 + i * 2 + 1) = (code \ 256) And &HFF
                Else
                    bytes(&HD5 + i * 2) = 0
                    bytes(&HD5 + i * 2 + 1) = 0
                End If
            Next

            bytes(&HF6) = cmbGender.SelectedIndex

            bytes(&HFB) = cmbStartClass.SelectedIndex

            'Left Hand 1
            For i = 0 To dgvWeapons.Rows.Count - 1
                Dim toMatch = Val(cllWeapons(cmbLeftHand1.FindStringExact(cmbLeftHand1.Text)))
                Dim possibleMatch = RInt32(&H2E0 + i * &H20)


                If toMatch = possibleMatch Then
                    WUInt32(&H238, i)
                End If
            Next
            WUInt32(&H28C, Val(cllWeapons(cmbLeftHand1.SelectedIndex)))

            'Right Hand 1
            For i = 0 To dgvWeapons.Rows.Count - 1
                Dim toMatch = Val(cllWeapons(cmbRightHand1.FindStringExact(cmbRightHand1.Text)))
                Dim possibleMatch = RInt32(&H2E0 + i * &H20)


                If toMatch = possibleMatch Then
                    WUInt32(&H23C, i)
                End If
            Next
            WUInt32(&H290, Val(cllWeapons(cmbRightHand1.SelectedIndex)))

            'Left Hand 2
            For i = 0 To dgvWeapons.Rows.Count - 1
                Dim toMatch = Val(cllWeapons(cmbLeftHand2.FindStringExact(cmbLeftHand2.Text)))
                Dim possibleMatch = RInt32(&H2E0 + i * &H20)


                If toMatch = possibleMatch Then
                    WUInt32(&H240, i)
                End If
            Next
            WUInt32(&H294, Val(cllWeapons(cmbLeftHand2.SelectedIndex)))

            'Right Hand 2
            For i = 0 To dgvWeapons.Rows.Count - 1
                Dim toMatch = Val(cllWeapons(cmbRightHand2.FindStringExact(cmbRightHand2.Text)))
                Dim possibleMatch = RInt32(&H2E0 + i * &H20)


                If toMatch = possibleMatch Then
                    WUInt32(&H244, i)
                End If
            Next
            WUInt32(&H298, Val(cllWeapons(cmbRightHand2.SelectedIndex)))

            'Arrows
            For i = 0 To dgvWeapons.Rows.Count - 1
                Dim toMatch = Val(cllWeapons(cmbArrows.FindStringExact(cmbArrows.Text)))
                Dim possibleMatch = RInt32(&H2E0 + i * &H20)


                If toMatch = possibleMatch Then
                    WUInt32(&H248, i)
                End If
            Next
            WUInt32(&H29C, Val(cllWeapons(cmbArrows.SelectedIndex)))

            'Bolts
            For i = 0 To dgvWeapons.Rows.Count - 1
                Dim toMatch = Val(cllWeapons(cmbBolts.FindStringExact(cmbBolts.Text)))
                Dim possibleMatch = RInt32(&H2E0 + i * &H20)


                If toMatch = possibleMatch Then
                    WUInt32(&H24C, i)
                End If
            Next
            WUInt32(&H2A0, Val(cllWeapons(cmbBolts.SelectedIndex)))


            'Helmet
            For i = 0 To dgvArmor.Rows.Count - 1
                Dim toMatch = Val(cllArmor(cmbHelmet.FindStringExact(cmbHelmet.Text)))
                Dim possibleMatch = RInt32(&H2E0 + (dgvWeapons.Rows.Count - 2 + i) * &H20)


                If toMatch = possibleMatch Then
                    WUInt32(&H250, i + dgvWeapons.Rows.Count - 2)
                End If
            Next
            WUInt32(&H2A4, Val(cllArmor(cmbHelmet.SelectedIndex)))

            'Chest
            For i = 0 To dgvArmor.Rows.Count - 1
                Dim toMatch = Val(cllArmor(cmbChest.FindStringExact(cmbChest.Text)))
                Dim possibleMatch = RInt32(&H2E0 + (dgvWeapons.Rows.Count - 2 + i) * &H20)


                If toMatch = possibleMatch Then
                    WUInt32(&H254, i + dgvWeapons.Rows.Count - 2)
                End If
            Next
            WUInt32(&H2A8, Val(cllArmor(cmbChest.SelectedIndex)))

            'Gauntlets
            For i = 0 To dgvArmor.Rows.Count - 1
                Dim toMatch = Val(cllArmor(cmbGauntlets.FindStringExact(cmbGauntlets.Text)))
                Dim possibleMatch = RInt32(&H2E0 + (dgvWeapons.Rows.Count - 2 + i) * &H20)


                If toMatch = possibleMatch Then
                    WUInt32(&H258, i + dgvWeapons.Rows.Count - 2)
                End If
            Next
            WUInt32(&H2AC, Val(cllArmor(cmbGauntlets.SelectedIndex)))

            'Leggings
            For i = 0 To dgvArmor.Rows.Count - 1
                Dim toMatch = Val(cllArmor(cmbLeggings.FindStringExact(cmbLeggings.Text)))
                Dim possibleMatch = RInt32(&H2E0 + (dgvWeapons.Rows.Count - 2 + i) * &H20)


                If toMatch = possibleMatch Then
                    WUInt32(&H25C, i + dgvWeapons.Rows.Count - 2)
                End If
            Next
            WUInt32(&H2B0, Val(cllArmor(cmbLeggings.SelectedIndex)))


            WUInt32(&H2B4, Val(cllHairstyles(cmbHairstyle.SelectedIndex)))

            'Ring 1
            For i = 0 To dgvArmor.Rows.Count - 1
                Dim toMatch = Val(cllRings(cmbRing1.FindStringExact(cmbRing1.Text)))
                Dim possibleMatch = RInt32(&H2E0 + (dgvWeapons.Rows.Count - 2 + dgvArmor.Rows.Count - 2 + i) * &H20)


                If toMatch = possibleMatch Then
                    WUInt32(&H260, i + dgvWeapons.Rows.Count - 2 + dgvArmor.Rows.Count - 2)
                End If
            Next
            WUInt32(&H2B8, Val(cllRings(cmbRing1.SelectedIndex)))

            'Ring 2
            For i = 0 To dgvArmor.Rows.Count - 1
                Dim toMatch = Val(cllRings(cmbRing2.FindStringExact(cmbRing2.Text)))
                Dim possibleMatch = RInt32(&H2E0 + (dgvWeapons.Rows.Count - 2 + dgvArmor.Rows.Count - 2 + i) * &H20)


                If toMatch = possibleMatch Then
                    WUInt32(&H264, i + dgvWeapons.Rows.Count - 2 + dgvArmor.Rows.Count - 2)
                End If
            Next
            WUInt32(&H2BC, Val(cllRings(cmbRing2.SelectedIndex)))

            'Goods 1
            For i = 0 To dgvGoods.Rows.Count - 1
                Dim toMatch = RInt32(&H2C0)
                Dim possibleMatch = RInt32(&H2E0 + (dgvWeapons.Rows.Count - 2 + dgvArmor.Rows.Count - 2 + dgvRings.Rows.Count - 2 + i) * &H20)


                If toMatch = possibleMatch Then
                    WUInt32(&H268, i + dgvWeapons.Rows.Count - 2 + dgvArmor.Rows.Count - 2 + dgvRings.Rows.Count - 2)
                End If
            Next
            'Goods 2
            For i = 0 To dgvGoods.Rows.Count - 1
                Dim toMatch = RInt32(&H2C4)
                Dim possibleMatch = RInt32(&H2E0 + (dgvWeapons.Rows.Count - 2 + dgvArmor.Rows.Count - 2 + dgvRings.Rows.Count - 2 + i) * &H20)


                If toMatch = possibleMatch Then
                    WUInt32(&H26C, i + dgvWeapons.Rows.Count - 2 + dgvArmor.Rows.Count - 2 + dgvRings.Rows.Count - 2)
                End If
            Next
            'Goods 3
            For i = 0 To dgvGoods.Rows.Count - 1
                Dim toMatch = RInt32(&H2C8)
                Dim possibleMatch = RInt32(&H2E0 + (dgvWeapons.Rows.Count - 2 + dgvArmor.Rows.Count - 2 + dgvRings.Rows.Count - 2 + i) * &H20)


                If toMatch = possibleMatch Then
                    WUInt32(&H270, i + dgvWeapons.Rows.Count - 2 + dgvArmor.Rows.Count - 2 + dgvRings.Rows.Count - 2)
                End If
            Next
            'Goods 4
            For i = 0 To dgvGoods.Rows.Count - 1
                Dim toMatch = RInt32(&H2CC)
                Dim possibleMatch = RInt32(&H2E0 + (dgvWeapons.Rows.Count - 2 + dgvArmor.Rows.Count - 2 + dgvRings.Rows.Count - 2 + i) * &H20)


                If toMatch = possibleMatch Then
                    WUInt32(&H274, i + dgvWeapons.Rows.Count - 2 + dgvArmor.Rows.Count - 2 + dgvRings.Rows.Count - 2)
                End If
            Next
            'Goods 5
            For i = 0 To dgvGoods.Rows.Count - 1
                Dim toMatch = RInt32(&H2D0)
                Dim possibleMatch = RInt32(&H2E0 + (dgvWeapons.Rows.Count - 2 + dgvArmor.Rows.Count - 2 + dgvRings.Rows.Count - 2 + i) * &H20)


                If toMatch = possibleMatch Then
                    WUInt32(&H278, i + dgvWeapons.Rows.Count - 2 + dgvArmor.Rows.Count - 2 + dgvRings.Rows.Count - 2)
                End If
            Next


            REM InsBytes(&H2C0, UInt32ToFourByte(cllItems(cmbQuickSlot1.SelectedIndex)))
            REM InsBytes(&H2C4, UInt32ToFourByte(cllItems(cmbQuickSlot2.SelectedIndex)))
            REM InsBytes(&H2C8, UInt32ToFourByte(cllItems(cmbQuickSlot3.SelectedIndex)))
            REM InsBytes(&H2CC, UInt32ToFourByte(cllItems(cmbQuickSlot4.SelectedIndex)))
            REM InsBytes(&H2D0, UInt32ToFourByte(cllItems(cmbQuickSlot5.SelectedIndex)))
            Dim invCount = Val(dgvWeapons.Rows.Count + dgvArmor.Rows.Count + dgvRings.Rows.Count + dgvGoods.Rows.Count - 4)
            WUInt32(&H2D4, invCount)
            WUInt32(&H10360, invCount)

            For i = 0 To &H800 - 1
                WInt32(&H2DC + i * &H20, -1)
                WInt32(&H2E0 + i * &H20, -1)
                WInt32(&H2E4 + i * &H20, 0)
                WInt32(&H2E8 + i * &H20, -1)
                WInt16(&H2EC + i * &H20, -1)
                WInt16(&H2EE + i * &H20, -1)
                WInt32(&H2F0 + i * &H20, 0)
                WInt32(&H2F4 + i * &H20, 0)
                WInt32(&H2F8 + i * &H20, 0)
            Next

            Dim invslot = 0

            If dgvWeapons.Rows.Count > 0 Then
                For i = 0 To dgvWeapons.Rows.Count - 2
                    WUInt32(&H2DC + invslot * &H20, 0)
                    WUInt32(&H2E0 + invslot * &H20, Val(cllWeapons(cmbLeftHand1.FindStringExact(dgvWeapons.Rows(i).Cells(0).FormattedValue))))
                    WUInt32(&H2E4 + invslot * &H20, Val(dgvWeapons.Rows(i).Cells(1).FormattedValue))    'ItemCount
                    WUInt32(&H2E8 + invslot * &H20, Val(dgvWeapons.Rows(i).Cells(2).FormattedValue))    'Idx1
                    WUInt16(&H2EC + invslot * &H20, Val(dgvWeapons.Rows(i).Cells(3).FormattedValue))    'Misc1
                    WUInt16(&H2EE + invslot * &H20, Val(dgvWeapons.Rows(i).Cells(4).FormattedValue))    'Idx2
                    WUInt32(&H2F0 + invslot * &H20, Val(dgvWeapons.Rows(i).Cells(5).FormattedValue))    'Misc2
                    WUInt32(&H2F4 + invslot * &H20, 0)
                    WUInt32(&H2F8 + invslot * &H20, 0)
                    WUInt32(&H10364 + Val(dgvWeapons.Rows(i).Cells(2).FormattedValue) * 8, Val(dgvWeapons.Rows(i).Cells(6).FormattedValue)) 'Durability
                    invslot += 1
                Next
            End If

            If dgvArmor.Rows.Count > 0 Then
                For i = 0 To dgvArmor.Rows.Count - 2
                    WUInt32(&H2DC + invslot * &H20, &H10000000)
                    WUInt32(&H2E0 + invslot * &H20, Val(cllArmor(cmbChest.FindStringExact(dgvArmor.Rows(i).Cells(0).FormattedValue))))
                    WUInt32(&H2E4 + invslot * &H20, Val(dgvArmor.Rows(i).Cells(1).FormattedValue))    'ItemCount
                    WUInt32(&H2E8 + invslot * &H20, Val(dgvArmor.Rows(i).Cells(2).FormattedValue))    'Idx1
                    WUInt16(&H2EC + invslot * &H20, Val(dgvArmor.Rows(i).Cells(3).FormattedValue))    'Misc1
                    WUInt16(&H2EE + invslot * &H20, Val(dgvArmor.Rows(i).Cells(4).FormattedValue))    'Idx2
                    WUInt32(&H2F0 + invslot * &H20, Val(dgvArmor.Rows(i).Cells(5).FormattedValue))    'Misc2
                    WUInt32(&H2F4 + invslot * &H20, 0)
                    WUInt32(&H2F8 + invslot * &H20, 0)
                    WUInt32(&H10364 + Val(dgvArmor.Rows(i).Cells(2).FormattedValue) * 8, Val(dgvArmor.Rows(i).Cells(6).FormattedValue)) 'Durability
                    invslot += 1
                Next
            End If

            If dgvRings.Rows.Count > 0 Then
                For i = 0 To dgvRings.Rows.Count - 2
                    WUInt32(&H2DC + invslot * &H20, &H20000000)
                    WUInt32(&H2E0 + invslot * &H20, Val(cllRings(cmbRing1.FindStringExact(dgvRings.Rows(i).Cells(0).FormattedValue))))
                    WUInt32(&H2E4 + invslot * &H20, Val(dgvRings.Rows(i).Cells(1).FormattedValue))    'ItemCount
                    WUInt32(&H2E8 + invslot * &H20, Val(dgvRings.Rows(i).Cells(2).FormattedValue))    'Idx1
                    WUInt16(&H2EC + invslot * &H20, Val(dgvRings.Rows(i).Cells(3).FormattedValue))    'Misc1
                    WUInt16(&H2EE + invslot * &H20, Val(dgvRings.Rows(i).Cells(4).FormattedValue))    'Idx2
                    WUInt32(&H2F0 + invslot * &H20, Val(dgvRings.Rows(i).Cells(5).FormattedValue))    'Misc2
                    WUInt32(&H2F4 + invslot * &H20, 0)
                    WUInt32(&H2F8 + invslot * &H20, 0)

                    invslot += 1
                Next
            End If

            If dgvGoods.Rows.Count > 0 Then
                For i = 0 To dgvGoods.Rows.Count - 2
                    WUInt32(&H2DC + invslot * &H20, &H40000000)
                    WUInt32(&H2E0 + invslot * &H20, Val(cllItems(cmbQuickSlot1.FindStringExact(dgvGoods.Rows(i).Cells(0).FormattedValue))))
                    WUInt32(&H2E4 + invslot * &H20, Val(dgvGoods.Rows(i).Cells(1).FormattedValue))    'ItemCount
                    WUInt32(&H2E8 + invslot * &H20, Val(dgvGoods.Rows(i).Cells(2).FormattedValue))    'Idx1
                    WUInt16(&H2EC + invslot * &H20, Val(dgvGoods.Rows(i).Cells(3).FormattedValue))    'Misc1
                    WUInt16(&H2EE + invslot * &H20, Val(dgvGoods.Rows(i).Cells(4).FormattedValue))    'Idx2
                    WUInt32(&H2F0 + invslot * &H20, Val(dgvGoods.Rows(i).Cells(5).FormattedValue))    'Misc2
                    WUInt32(&H2F4 + invslot * &H20, 0)
                    WUInt32(&H2F8 + invslot * &H20, 0)

                    invslot += 1
                Next
            End If

            WUInt32(&H102E0, Val(Val(txtSpellSlots.Text)))
            WUInt32(&H1030C, Val(Val(txtMiracleSlots.Text)))

            WUInt32(&H143E8, Val(dgvSpells.Rows.Count - 1))
            invslot = 0
            If dgvSpells.Rows.Count > 0 Then
                For i = 0 To dgvSpells.Rows.Count - 2
                    WUInt32(&H143EC + invslot * &H10, Val(Array.IndexOf(cllSpellStatus, dgvSpells.Rows(i).Cells(1).FormattedValue)))
                    WUInt32(&H143F0 + invslot * &H10, Val(cllSpells(cmbSpellSlot1.FindStringExact(dgvSpells.Rows(i).Cells(0).FormattedValue))))
                    WUInt32(&H143F4 + invslot * &H10, Val(dgvSpells.Rows(i).Cells(2).FormattedValue))
                    WUInt32(&H143F8 + invslot * &H10, Val(dgvSpells.Rows(i).Cells(3).FormattedValue))
                    invslot += 1
                Next
            End If

            WSingle(&H14368, Val(txtHairR.Text))
            WSingle(&H1436C, Val(txtHairG.Text))
            WSingle(&H14370, Val(txtHairB.Text))


            WSingle(&H1EBF0, Val(txtCharTendency.Text))

            WSingle(&H1EBF8, Val(txtNexusTendency.Text))
            WSingle(&H1EBFC, Val(txtNexusTendency.Text))
            WSingle(&H1EC00, Val(txtW1Tendency.Text))
            WSingle(&H1EC04, Val(txtW1Tendency.Text))
            WSingle(&H1EC08, Val(txtW4Tendency.Text))
            WSingle(&H1EC0C, Val(txtW4Tendency.Text))
            WSingle(&H1EC10, Val(txtW3Tendency.Text))
            WSingle(&H1EC14, Val(txtW3Tendency.Text))
            WSingle(&H1EC18, Val(txtW5Tendency.Text))
            WSingle(&H1EC1C, Val(txtW5Tendency.Text))
            WSingle(&H1EC20, Val(txtW2Tendency.Text))
            WSingle(&H1EC24, Val(txtW2Tendency.Text))

            bytes(&H1EC58) = Val(txtClearCount.Text)

            bytes(&H1F965) = (bytes(&H1F965) And &HBF) Or &H40 * ((Not chkArchSealed.Checked) * -1)

            bytes(&H1FD55) = (bytes(&H1FD55) And &HFB) Or &H4 * (chkEdWorking.Checked * -1)
            bytes(&H1FD55) = (bytes(&H1FD55) And &HF7) Or &H8 * (chkEdHostile.Checked * -1)
            bytes(&H1FD55) = (bytes(&H1FD55) And &HEF) Or &H10 * (chkEdDead.Checked * -1)

            bytes(&H1FD75) = (bytes(&H1FD75) And &HBF) Or &H40 * (chkThomasFriendly.Checked * -1)
            bytes(&H1FD75) = (bytes(&H1FD75) And &H7F) Or &H80 * (chkThomasHostile.Checked * -1)
            bytes(&H1FD76) = (bytes(&H1FD76) And &HFE) Or &H1 * (chkThomasDead.Checked * -1)

            bytes(&H1FD81) = (bytes(&H1FD81) And &HFE) Or &H1 * (chkBoldwinFriendly.Checked * -1)
            bytes(&H1FD81) = (bytes(&H1FD81) And &HFD) Or &H2 * (chkBoldwinHostile.Checked * -1)
            bytes(&H1FD81) = (bytes(&H1FD81) And &HFB) Or &H4 * (chkBoldwinDead.Checked * -1)

            BytesToFile(filename, bytes)





            filename = txtF2.Text
            bytes = FileToBytes(filename)


            Dim saveslot = nmbSaveNum.Value - 1


            For i = 0 To &H10
                If i < txtName.Text.Length Then
                    Dim code2 As Integer = Microsoft.VisualBasic.AscW(txtName.Text(i))
                    If code2 < 0 Then code2 = code2 + 65536
                    bytes(&H21D + (saveslot * &H140) + i * 2) = code2 And &HFF
                    bytes(&H21D + (saveslot * &H140) + i * 2 + 1) = (code2 \ 256) And &HFF
                Else
                    bytes(&H21D + (saveslot * &H140) + i * 2) = 0
                    bytes(&H21D + (saveslot * &H140) + i * 2 + 1) = 0
                End If
            Next

            WInt8(&H24C, Val(txtWorld.Text))





            BytesToFile(filename, bytes)

            MsgBox("保存完成")
        Catch ex As Exception
            MsgBox("保存失败，无具体原因。可能你或我做了些蠢事……" & ex.Message)
        End Try
    End Sub

    Private Sub txtDeSBrowse_Click(sender As System.Object, e As System.EventArgs) Handles btnDeSBrowse.Click
        Dim openDlg As New OpenFileDialog()
        openDlg.Filter = "恶魔之魂存档|PARAM.SFO"
        openDlg.Title = "请选择你的存档文件"

        If openDlg.ShowDialog() = System.Windows.Forms.DialogResult.OK Then txtDeSFolder.Text = Microsoft.VisualBasic.Left(openDlg.FileName, openDlg.FileName.Length - 9)
    End Sub
    Private Sub txtDeSFile_TextChanged(sender As System.Object, e As System.EventArgs) Handles txtDeSFolder.TextChanged
        folder = UCase(txtDeSFolder.Text)
    End Sub
    Private Sub cmbLocations_TextChanged(sender As System.Object, e As System.EventArgs) Handles cmbLocations.SelectedIndexChanged
        Dim area As WarpAreas
        area = cllWarps.Item(cmbLocations.SelectedIndex)

        txtWorld.Text = area.world
        txtBlock.Text = area.block
        txtXpos.Text = area.x
        txtYpos.Text = area.y
        txtZpos.Text = area.z
        txtRot.Text = area.rot

    End Sub
    REM txtWorld
    Private Sub txtWorld_TextChanged(sender As System.Object, e As System.EventArgs) Handles txtWorld.TextChanged
        Select Case txtWorld.Text
            Case "1"
                lblWorldName.Text = "楔之神殿"
            Case "2"
                lblWorldName.Text = "柏雷塔尼亚宫殿"
            Case "3"
                lblWorldName.Text = "风暴神殿"
            Case "4"
                lblWorldName.Text = "拉特拉亚之塔"
            Case "5"
                lblWorldName.Text = "污秽山谷"
            Case "6"
                lblWorldName.Text = "岩牙坑道"
            Case "7"
                lblWorldName.Text = "北限"
            Case "8"
                lblWorldName.Text = "教学区域"
            Case Else
                lblWorldName.Text = "（未知）"
        End Select
    End Sub

    Sub InitArrays()
        cllWarps.Add(New WarpAreas With {.name = "楔之神殿", .world = 1, .block = 0, .x = 0, .y = 0, .z = 0, .rot = 0})

        cllWarps.Add(New WarpAreas With {.name = "柏雷塔尼亚城门 起点", .world = 2, .block = 0, .x = 17.5, .y = 21.2, .z = -159.3, .rot = 3})
        cllWarps.Add(New WarpAreas With {.name = "柏雷塔尼亚城门 刑场", .world = 2, .block = 0, .x = 9, .y = 19.2, .z = -112.4, .rot = 3})
        cllWarps.Add(New WarpAreas With {.name = "柏雷塔尼亚城门 方阵兵", .world = 2, .block = 0, .x = 18, .y = 30.3, .z = -45.7, .rot = 3})
        cllWarps.Add(New WarpAreas With {.name = "领主之道 起点", .world = 2, .block = 1, .x = 17.5, .y = 30.3, .z = 30, .rot = -3.1})
        cllWarps.Add(New WarpAreas With {.name = "领主之道 塔之骑士", .world = 2, .block = 1, .x = 16, .y = 48.1, .z = 418, .rot = -3.1})
        cllWarps.Add(New WarpAreas With {.name = "内部区域 起点", .world = 2, .block = 2, .x = 13.61, .y = 49.85532, .z = 490, .rot = 3.096834})
        cllWarps.Add(New WarpAreas With {.name = "内部区域 远古恶魔", .world = 2, .block = 2, .x = -106.7565, .y = 82.64002, .z = 574.7698, .rot = 2.242868})
        cllWarps.Add(New WarpAreas With {.name = "内部区域 穿刺者", .world = 2, .block = 2, .x = -126.4532, .y = 89.85522, .z = 698.9859, .rot = -2.730344})
        cllWarps.Add(New WarpAreas With {.name = "王之塔 起点", .world = 2, .block = 3, .x = -127.597, .y = 89.85522, .z = 700.4396, .rot = -3.011745})
        cllWarps.Add(New WarpAreas With {.name = "王之塔 老王阿尔朗特", .world = 2, .block = 3, .x = -10.75906, .y = 137.3006, .z = 989.5961, .rot = 3.133526})

        cllWarps.Add(New WarpAreas With {.name = "岛屿之端 起点", .world = 3, .block = 1, .x = 7.97, .y = 94.03558, .z = -284.7, .rot = 0.08726646})
        cllWarps.Add(New WarpAreas With {.name = "岛屿之端 审判者", .world = 3, .block = 1, .x = -5.172104, .y = 99.95853, .z = -420.9297, .rot = 0.07574177})
        cllWarps.Add(New WarpAreas With {.name = "仪式之道 起点", .world = 3, .block = 2, .x = -5.78, .y = 76.12911, .z = -480.2, .rot = 0.07574177})
        cllWarps.Add(New WarpAreas With {.name = "仪式之道 古代英雄", .world = 3, .block = 2, .x = -5.012064, .y = 2.089462, .z = -381.961, .rot = 0})
        cllWarps.Add(New WarpAreas With {.name = "风暴祭坛 雾门", .world = 3, .block = 3, .x = -4.8, .y = 6.7, .z = -450.9, .rot = 0})

        cllWarps.Add(New WarpAreas With {.name = "希望之牢 起点", .world = 4, .block = 0, .x = 0.382294, .y = -0.3461628, .z = -9.23798, .rot = -0.1425018})
        cllWarps.Add(New WarpAreas With {.name = "希望之牢 愚者的偶像", .world = 4, .block = 0, .x = 183.7712, .y = -8.960713, .z = -90.99716, .rot = -1.575552})
        cllWarps.Add(New WarpAreas With {.name = "上位拉特利亚 起点", .world = 4, .block = 1, .x = 269.4036, .y = 63.291, .z = -90.70319, .rot = -1.56773})
        cllWarps.Add(New WarpAreas With {.name = "上位拉特利亚 食人魔", .world = 4, .block = 1, .x = 451.1812, .y = 153.7941, .z = -152.2556, .rot = -0.2376647})
        cllWarps.Add(New WarpAreas With {.name = "象牙之塔 老僧", .world = 4, .block = 2, .x = 569.6729, .y = 158.8221, .z = -160.2182, .rot = 0.4399822})

        cllWarps.Add(New WarpAreas With {.name = "堕落深渊 起点", .world = 5, .block = 0, .x = -115.79, .y = 56.5891, .z = 16.65, .rot = -0.2376647})
        cllWarps.Add(New WarpAreas With {.name = "堕落深渊 水蛭魔", .world = 5, .block = 0, .x = 1.473584, .y = 15.29887, .z = 3.775853, .rot = -0.2637722})
        cllWarps.Add(New WarpAreas With {.name = "悲伤沼泽 起点", .world = 5, .block = 1, .x = 84.57, .y = -1.534048, .z = -99.97, .rot = -0.2637722})
        cllWarps.Add(New WarpAreas With {.name = "悲伤沼泽 污泥巨像", .world = 5, .block = 1, .x = 98.96488, .y = -21.90017, .z = -395.5395, .rot = 0.3486967})
        cllWarps.Add(New WarpAreas With {.name = "腐烂避风港 少女亚斯特蕾亚", .world = 5, .block = 2, .x = 92.57685, .y = -38.71596, .z = -476.3642, .rot = -1.478803})

        cllWarps.Add(New WarpAreas With {.name = "锻造之地 起点", .world = 6, .block = 0, .x = 112, .y = -2.811987, .z = 8.07, .rot = 1.665429})
        cllWarps.Add(New WarpAreas With {.name = "锻造之地 甲壳蜘蛛", .world = 6, .block = 0, .x = 177.5481, .y = 0, .z = 172.3042, .rot = 0.1381938})
        cllWarps.Add(New WarpAreas With {.name = "坑道都市 起点", .world = 6, .block = 1, .x = 176.8457, .y = 0, .z = 94.86987, .rot = 0.03116584})
        cllWarps.Add(New WarpAreas With {.name = "坑道都市 火焰潜伏者", .world = 6, .block = 1, .x = 139.0844, .y = -83.3575, .z = -43.80231, .rot = 0.06576228})
        cllWarps.Add(New WarpAreas With {.name = "地下神殿 起点", .world = 6, .block = 2, .x = 139.02, .y = -81.5069, .z = -104, .rot = 0.06576228})
        cllWarps.Add(New WarpAreas With {.name = "地下神殿 龙神", .world = 6, .block = 2, .x = 139.4885, .y = -90.43664, .z = -174.8595, .rot = -0.08869052})


        cmbLocations.Items.Clear()
        For Each warp In cllWarps
            cmbLocations.Items.Add(warp.name)
        Next


        'Look upon my works ye mighty, and despair....
        cllSpells = {&H0, &H1, &H2, &H3, &H4, &H64, &H3E8, &H3E9, &H3EA, &H3EB, &H3EC, &H3ED, &H3EE, &H3EF, &H3F0, &H3F1, &H3F2, &H3F3, &H3F4, &H3F5, &H3F6, &H3F7, &H3F8, &H3F9, &H3FA, &H3FB, &H3FC, &H3FD, &H7D0, &H7D1, &H7D2, &H7D3, &H7D4, &H7D5, &H7D6, &H7D7, &H7D8, &H7D9, &H7DA, &H7DB}
        cllRings = {0, &H64, &H65, &H66, &H67, &H68, &H69, &H6A, &H6B, &H6C, &H6D, &H6E, &H6F, &H70, &H71,
                    &H72, &H73, &H74, &H75, &H76, &H77, &H78, &H79, &H7A, &H7B, &H7C, &H7D, &H7E, &HFFFFFFFF&}
        cllHairstyles = {&H7A120, &H7A184, &H7A1E8, &H7A24C, &H7A2B0, &H7A314, &H7A378, &H7A3DC, &H7A440, &H7A4A4, &H7A508,
                         &H7A56C, &H7A5D0, &H7A634, &H7A698, &H7A6FC, &H7A760, &H7A7C4, &H7A828, &H7A88C, &H900B0, &HFFFFFFFF&}
        cllWeapons = {&H1, &H2, &H2710, &H2711, &H2712, &H2713, &H2714, &H2715, &H2716, &H2717,
            &H2718, &H2719, &H271A, &H271B, &H271C, &H271D, &H271E, &H271F, &H2725, &H2726,
            &H2727, &H2728, &H2729, &H272F, &H2730, &H2731, &H2732, &H2733, &H2739, &H273A,
            &H273B, &H273C, &H273D, &H2743, &H2744, &H2745, &H2746, &H2747, &H2774, &H2775,
            &H2776, &H2777, &H2778, &H2779, &H277A, &H277B, &H277C, &H277D, &H277E, &H277F,
            &H2780, &H2781, &H2782, &H2783, &H2789, &H278A, &H278B, &H278C, &H278D, &H2793,
            &H2794, &H2795, &H2796, &H2797, &H279D, &H279E, &H279F, &H27A0, &H27A1, &H27A7,
            &H27A8, &H27A9, &H27AA, &H27AB, &H27D8, &H27D9, &H27DA, &H27DB, &H27DC, &H27DD,
            &H27DE, &H27DF, &H27E0, &H27E1, &H27E2, &H27E3, &H27E4, &H27E5, &H27E6, &H27E7,
            &H27ED, &H27EE, &H27EF, &H27F0, &H27F1, &H27F7, &H27F8, &H27F9, &H27FA, &H27FB,
            &H2801, &H2802, &H2803, &H2804, &H2805, &H280B, &H280C, &H280D, &H280E, &H280F,
            &H28A0, &H28A1, &H28A2, &H28A3, &H28A4, &H28A5, &H2904, &H2905, &H2906, &H2907,
            &H2908, &H2909, &H2968, &H2969, &H296A, &H296B, &H296C, &H296D, &H29CC, &H29CD,
            &H29CE, &H29CF, &H29D0, &H29D1, &H29D2, &H29D3, &H29D4, &H29D5, &H29D6, &H29D7,
            &H29D8, &H29D9, &H29DA, &H29DB, &H29E1, &H29E2, &H29E3, &H29EB, &H29EC, &H29ED,
            &H29EE, &H29EF, &H29F5, &H29F6, &H29F7, &H29F8, &H29F9, &H29FF, &H2A00, &H2A01,
            &H2A02, &H2A03, &H2A09, &H2A0A, &H2A0B, &H2A0C, &H2A0D, &H4A38, &H4E20, &H4E21,
            &H4E22, &H4E23, &H4E24, &H4E25, &H4E26, &H4E27, &H4E28, &H4E29, &H4E2A, &H4E2B,
            &H4E2C, &H4E2D, &H4E2E, &H4E2F, &H4E35, &H4E36, &H4E37, &H4E38, &H4E39, &H4E3F,
            &H4E40, &H4E41, &H4E42, &H4E43, &H4E49, &H4E4A, &H4E4B, &H4E4C, &H4E4D, &H4E53,
            &H4E54, &H4E55, &H4E56, &H4E57, &H4E84, &H4E85, &H4E86, &H4E87, &H4E88, &H4E89,
            &H4E8A, &H4E8B, &H4E8C, &H4E8D, &H4E8E, &H4E8F, &H4E90, &H4E91, &H4E92, &H4E93,
            &H4E99, &H4E9A, &H4E9B, &H4E9C, &H4E9D, &H4EA3, &H4EA4, &H4EA5, &H4EA6, &H4EA7,
            &H4EAD, &H4EAE, &H4EAF, &H4EB0, &H4EB1, &H4EB7, &H4EB8, &H4EB9, &H4EBA, &H4EBB,
            &H4EC1, &H4EC2, &H4EC3, &H4EC4, &H4EC5, &H4EE8, &H4EE9, &H4EEA, &H4EEB, &H4EEC,
            &H4EED, &H4EEE, &H4EEF, &H4EF0, &H4EF1, &H4EF2, &H4EF3, &H4EF4, &H4EF5, &H4EF6,
            &H4EF7, &H4EFD, &H4EFE, &H4EFF, &H4F00, &H4F01, &H4F07, &H4F08, &H4F09, &H4F0A,
            &H4F0B, &H4F11, &H4F12, &H4F13, &H4F14, &H4F15, &H4F1B, &H4F1C, &H4F1D, &H4F1E,
            &H4F1F, &H4F4C, &H4F4D, &H4F4E, &H4F4F, &H4F50, &H4F51, &H4F52, &H4F53, &H4F54,
            &H4F55, &H4F56, &H4F57, &H4F58, &H4F59, &H4F5A, &H4F5B, &H4F61, &H4F62, &H4F63,
            &H4F64, &H4F65, &H4F6B, &H4F6C, &H4F6D, &H4F6E, &H4F6F, &H4F75, &H4F76, &H4F77,
            &H4F78, &H4F79, &H4F7F, &H4F80, &H4F81, &H4F82, &H4F83, &H4F89, &H4F8A, &H4F8B,
            &H4F8C, &H4F8D, &H4FB0, &H4FB1, &H4FB2, &H4FB3, &H4FB4, &H4FB5, &H4FB6, &H4FB7,
            &H4FB8, &H4FB9, &H4FBA, &H4FBB, &H4FBC, &H4FBD, &H4FBE, &H4FBF, &H4FC5, &H4FC6,
            &H4FC7, &H4FC8, &H4FC9, &H4FCF, &H4FD0, &H4FD1, &H4FD2, &H4FD3, &H4FD9, &H4FDA,
            &H4FDB, &H4FDC, &H4FDD, &H4FE3, &H4FE4, &H4FE5, &H4FE6, &H4FE7, &H5014, &H5015,
            &H5016, &H5017, &H5018, &H5019, &H501A, &H501B, &H501C, &H501D, &H501E, &H501F,
            &H5020, &H5021, &H5022, &H5023, &H5029, &H502A, &H502B, &H502C, &H502D, &H5033,
            &H5034, &H5035, &H5036, &H5037, &H503D, &H503E, &H503F, &H5040, &H5041, &H5047,
            &H5048, &H5049, &H504A, &H504B, &H5078, &H5079, &H507A, &H507B, &H507C, &H507D,
            &H507E, &H507F, &H5080, &H5081, &H5082, &H5083, &H5084, &H5085, &H5086, &H5087,
            &H508D, &H508E, &H508F, &H5090, &H5091, &H5097, &H5098, &H5099, &H509A, &H509B,
            &H50A1, &H50A2, &H50A3, &H50A4, &H50A5, &H50AB, &H50AC, &H50AD, &H50AE, &H50AF,
            &H50DC, &H50DD, &H50DE, &H50DF, &H50E0, &H50E1, &H5140, &H5141, &H5142, &H5143,
            &H5144, &H5145, &H51A4, &H5208, &H526C, &H526D, &H526E, &H526F, &H5270, &H5271,
            &H5272, &H5273, &H5334, &H5335, &H5336, &H5337, &H5338, &H5339, &H533A, &H533B,
            &H533C, &H533D, &H533E, &H533F, &H5340, &H5341, &H5342, &H5343, &H5349, &H534A,
            &H534B, &H534C, &H534D, &H5353, &H5354, &H5355, &H5356, &H5357, &H535D, &H535E,
            &H535F, &H5360, &H5361, &H5367, &H5368, &H5369, &H536A, &H536B, &H5398, &H53FC,
            &H53FD, &H5460, &H5461, &H5462, &H5463, &H5464, &H5465, &H54C4, &H5528, &H5529,
            &H552A, &H552B, &H552C, &H552D, &H558C, &H558D, &H558E, &H558F, &H5590, &H5591,
            &H7148, &H7530, &H7531, &H7532, &H7533, &H7534, &H7535, &H7536, &H7537, &H7538,
            &H7539, &H753A, &H753B, &H753C, &H753D, &H753E, &H753F, &H7545, &H7546, &H7547,
            &H7548, &H7549, &H754F, &H7550, &H7551, &H7552, &H7553, &H7559, &H755A, &H755B,
            &H755C, &H755D, &H7563, &H7564, &H7565, &H7566, &H7567, &H7594, &H7595, &H7596,
            &H7597, &H7598, &H7599, &H759A, &H759B, &H759C, &H759D, &H759E, &H759F, &H75A0,
            &H75A1, &H75A2, &H75A3, &H75A9, &H75AA, &H75AB, &H75AC, &H75AD, &H75B3, &H75B4,
            &H75B5, &H75B6, &H75B7, &H75BD, &H75BE, &H75BF, &H75C0, &H75C1, &H75C7, &H75C8,
            &H75C9, &H75CA, &H75CB, &H75F8, &H75F9, &H75FA, &H75FB, &H75FC, &H75FD, &H765C,
            &H765D, &H765E, &H765F, &H7660, &H7661, &H7662, &H7663, &H7664, &H7665, &H7666,
            &H7667, &H7668, &H7669, &H766A, &H766B, &H7671, &H7672, &H7673, &H7674, &H7675,
            &H767B, &H767C, &H767D, &H767E, &H767F, &H7685, &H7686, &H7687, &H7688, &H7689,
            &H768F, &H7690, &H7691, &H7692, &H7693, &H76C0, &H76C1, &H76C2, &H76C3, &H76C4,
            &H76C5, &H76C6, &H76C7, &H9858, &H9C40, &H9C41, &H9C42, &H9C43, &H9C44, &H9C45,
            &H9C46, &H9C47, &H9C48, &H9C49, &H9C4A, &H9C4B, &H9C4C, &H9C4D, &H9C4E, &H9C4F,
            &H9C55, &H9C56, &H9C57, &H9C58, &H9C59, &H9C5F, &H9C60, &H9C61, &H9C62, &H9C63,
            &H9C69, &H9C6A, &H9C6B, &H9C6C, &H9C6D, &H9C73, &H9C74, &H9C75, &H9C76, &H9C77,
            &H9C7D, &H9C7E, &H9C7F, &H9C80, &H9C81, &H9CA4, &H9CA5, &H9CA6, &H9CA7, &H9CA8,
            &H9CA9, &H9CAA, &H9CAB, &H9CAC, &H9CAD, &H9CAE, &H9CAF, &H9CB0, &H9CB1, &H9CB2,
            &H9CB3, &H9CB9, &H9CBA, &H9CBB, &H9CBC, &H9CBD, &H9CC3, &H9CC4, &H9CC5, &H9CC6,
            &H9CC7, &H9CCD, &H9CCE, &H9CCF, &H9CD0, &H9CD1, &H9CD7, &H9CD8, &H9CD9, &H9CDA,
            &H9CDB, &H9CE1, &H9CE2, &H9CE3, &H9CE4, &H9CE5, &H9D08, &H9D09, &H9D0A, &H9D0B,
            &H9D0C, &H9D0D, &H9D0E, &H9D0F, &H9D10, &H9D11, &H9D12, &H9D13, &H9D14, &H9D15,
            &H9D16, &H9D17, &H9D1D, &H9D1E, &H9D1F, &H9D20, &H9D21, &H9D27, &H9D28, &H9D29,
            &H9D2A, &H9D2B, &H9D31, &H9D32, &H9D33, &H9D34, &H9D35, &H9D3B, &H9D3C, &H9D3D,
            &H9D3E, &H9D3F, &H9D45, &H9D46, &H9D47, &H9D48, &H9D49, &H9D6C, &H9D6D, &H9D6E,
            &H9D6F, &H9D70, &H9D71, &H9D72, &H9D73, &H9D74, &H9D75, &H9D76, &H9D77, &H9D78,
            &H9D79, &H9D7A, &H9D7B, &H9D81, &H9D82, &H9D83, &H9D84, &H9D85, &H9D8B, &H9D8C,
            &H9D8D, &H9D8E, &H9D8F, &H9D95, &H9D96, &H9D97, &H9D98, &H9D99, &H9D9F, &H9DA0,
            &H9DA1, &H9DA2, &H9DA3, &H9DA9, &H9DAA, &H9DAB, &H9DAC, &H9DAD, &H9DD0, &H9DD1,
            &H9DD2, &H9DD3, &H9DD4, &H9DD5, &H9DD6, &H9DD7, &H9DD8, &H9DD9, &H9DDA, &H9DDB,
            &H9DDC, &H9DDD, &H9DDE, &H9DDF, &H9DE5, &H9DE6, &H9DE7, &H9DE8, &H9DE9, &H9DEF,
            &H9DF0, &H9DF1, &H9DF2, &H9DF3, &H9DF9, &H9DFA, &H9DFB, &H9DFC, &H9DFD, &H9E03,
            &H9E04, &H9E05, &H9E06, &H9E07, &H9E0D, &H9E0E, &H9E0F, &H9E10, &H9E11, &H9E34,
            &H9E35, &H9E36, &H9E37, &H9E38, &H9E39, &H9E98, &H9E99, &H9E9A, &H9E9B, &H9E9C,
            &H9E9D, &H9EFC, &H9EFD, &H9EFE, &H9EFF, &H9F00, &H9F01, &H9FC4, &H9FC5, &H9FC6,
            &H9FC7, &H9FC8, &H9FC9, &H9FCA, &H9FCB, &H9FCC, &HBF68, &HC350, &HC351, &HC352,
            &HC353, &HC354, &HC355, &HC356, &HC357, &HC358, &HC359, &HC35A, &HC35B, &HC35C,
            &HC35D, &HC35E, &HC35F, &HC365, &HC366, &HC367, &HC368, &HC369, &HC36F, &HC370,
            &HC371, &HC372, &HC373, &HC379, &HC37A, &HC37B, &HC37C, &HC37D, &HC383, &HC384,
            &HC385, &HC386, &HC387, &HC418, &HC419, &HC41A, &HC41B, &HC41C, &HC41D, &HC41E,
            &HC41F, &HC420, &HC421, &HC422, &HC423, &HC424, &HC425, &HC426, &HC427, &HC42D,
            &HC42E, &HC42F, &HC430, &HC431, &HC437, &HC438, &HC439, &HC43A, &HC43B, &HC441,
            &HC442, &HC443, &HC444, &HC445, &HC44B, &HC44C, &HC44D, &HC44E, &HC44F, &HC47C,
            &HC47D, &HC47E, &HC47F, &HC480, &HC481, &HC482, &HC483, &HC484, &HC485, &HC486,
            &HC487, &HC488, &HC489, &HC48A, &HC48B, &HC491, &HC492, &HC493, &HC494, &HC495,
            &HC49B, &HC49C, &HC49D, &HC49E, &HC49F, &HC4A5, &HC4A6, &HC4A7, &HC4A8, &HC4A9,
            &HC4AF, &HC4B0, &HC4B1, &HC4B2, &HC4B3, &HC4E0, &HC4E1, &HC4E2, &HC4E3, &HC4E4,
            &HC4E5, &HC4E6, &HC4E7, &HC4E8, &HC4E9, &HC4EA, &HC4EB, &HC4EC, &HC4ED, &HC4EE,
            &HC4EF, &HC4F5, &HC4F6, &HC4F7, &HC4F8, &HC4F9, &HC4FF, &HC500, &HC501, &HC502,
            &HC503, &HC509, &HC50A, &HC50B, &HC50C, &HC50D, &HC513, &HC514, &HC515, &HC516,
            &HC517, &HC544, &HC545, &HC546, &HC547, &HC548, &HE678, &HEA60, &HEA61, &HEA62,
            &HEA63, &HEA64, &HEA65, &HEA6B, &HEA6C, &HEA6D, &HEA6E, &HEA6F, &HEAC4, &HEAC5,
            &HEAC6, &HEAC7, &HEAC8, &HEAC9, &HEACF, &HEAD0, &HEAD1, &HEAD2, &HEAD3, &HEAD9,
            &HEADA, &HEADB, &HEADC, &HEADD, &HEADE, &HEADF, &HEAE0, &HEAE1, &HEAE2, &HEAE3,
            &HEAE4, &HEAE5, &HEAE6, &HEAE7, &HEAED, &HEAEE, &HEAEF, &HEAF0, &HEAF1, &HEAF7,
            &HEAF8, &HEAF9, &HEAFA, &HEAFB, &HEB28, &HEB29, &HEB2A, &HEB2B, &HEB2C, &HEB2D,
            &HEB2E, &HEB2F, &HEB30, &HEB31, &HEB32, &HEB33, &HEB34, &HEB35, &HEB36, &HEB37,
            &HEB3D, &HEB3E, &HEB3F, &HEB40, &HEB41, &HEB47, &HEB48, &HEB49, &HEB4A, &HEB4B,
            &HEB51, &HEB52, &HEB53, &HEB54, &HEB55, &HEB5B, &HEB5C, &HEB5D, &HEB5E, &HEB5F,
            &HEB8C, &HEB8D, &HEB8E, &HEB8F, &HEB90, &HEB91, &HEB97, &HEB98, &HEB99, &HEB9A,
            &HEB9B, &HEBA1, &HEBA2, &HEBA3, &HEBA4, &HEBA5, &HEBA6, &HEBA7, &HEBA8, &HEBA9,
            &HEBAA, &HEBAB, &HEBAC, &HEBAD, &HEBAE, &HEBAF, &HEBB5, &HEBB6, &HEBB7, &HEBB8,
            &HEBB9, &HEBBF, &HEBC0, &HEBC1, &HEBC2, &HEBC3, &HEBF0, &HEBF1, &HEBF2, &HEBF3,
            &HEBF4, &HEBF5, &HEBFB, &HEBFC, &HEBFD, &HEBFE, &HEBFF, &HEC54, &HEC55, &HEC56,
            &HEC57, &HEC58, &HEC59, &HECB8, &HECB9, &HECBA, &HECBB, &HECBC, &HECBD, &HECBE,
            &HECBF, &HECC0, &HECC1, &HECC2, &HECC3, &HECC4, &HECC5, &HECC6, &HECC7, &HECCD,
            &HECCE, &HECCF, &HECD0, &HECD1, &HECD7, &HECD8, &HECD9, &HECDA, &HECDB, &HECE1,
            &HECE2, &HECE3, &HECE4, &HECE5, &HECEB, &HECEC, &HECED, &HECEE, &HECEF, &HED1C,
            &HED1D, &HED1E, &HED1F, &HED20, &HED21, &HED22, &HED23, &HED80, &H10D88, &H11170,
            &H11171, &H11172, &H11173, &H11174, &H11175, &H11176, &H11177, &H11178, &H11179,
            &H1117A, &H1117B, &H1117C, &H1117D, &H1117E, &H1117F, &H11185, &H11186, &H11187,
            &H11188, &H11189, &H1118F, &H11190, &H11191, &H11192, &H11193, &H11199, &H1119A,
            &H1119B, &H1119C, &H1119D, &H111A3, &H111A4, &H111A5, &H111A6, &H111A7, &H111D4,
            &H111D5, &H111D6, &H111D7, &H111D8, &H111D9, &H111DA, &H111DB, &H111DC, &H111DD,
            &H111DE, &H111DF, &H111E0, &H111E1, &H111E2, &H111E3, &H111E9, &H111EA, &H111EB,
            &H111EC, &H111ED, &H111F3, &H111F4, &H111F5, &H111F6, &H111F7, &H111FD, &H111FE,
            &H111FF, &H11200, &H11201, &H11207, &H11208, &H11209, &H1120A, &H1120B, &H1129C,
            &H1129D, &H1129E, &H1129F, &H112A0, &H112A1, &H11300, &H11301, &H11302, &H11303,
            &H11304, &H11305, &H13498, &H13880, &H13881, &H13882, &H13883, &H13884, &H13885,
            &H13886, &H13887, &H13888, &H13889, &H1388A, &H1388B, &H1388C, &H1388D, &H1388E,
            &H1388F, &H13895, &H13896, &H13897, &H13898, &H13899, &H1389F, &H138A0, &H138A1,
            &H138A2, &H138A3, &H138A9, &H138AA, &H138AB, &H138AC, &H138AD, &H138B3, &H138B4,
            &H138B5, &H138B6, &H138B7, &H138BD, &H138BE, &H138BF, &H138C0, &H138C1, &H138E4,
            &H138E5, &H138E6, &H138E7, &H138E8, &H138E9, &H138EA, &H138EB, &H138EC, &H138ED,
            &H138EE, &H138EF, &H138F0, &H138F1, &H138F2, &H138F3, &H138F9, &H138FA, &H138FB,
            &H13903, &H13904, &H13905, &H13906, &H13907, &H1390D, &H1390E, &H1390F, &H13910,
            &H13911, &H13917, &H13918, &H13919, &H1391A, &H1391B, &H13921, &H13922, &H13923,
            &H13924, &H13925, &H13948, &H13949, &H1394A, &H1394B, &H1394C, &H1394D, &H1394E,
            &H1394F, &H13950, &H13951, &H13952, &H13953, &H13954, &H13955, &H13956, &H13957,
            &H1395D, &H1395E, &H1395F, &H13967, &H13968, &H13969, &H1396A, &H1396B, &H13971,
            &H13972, &H13973, &H13974, &H13975, &H1397B, &H1397C, &H1397D, &H1397E, &H1397F,
            &H13985, &H13986, &H13987, &H13988, &H13989, &H139AC, &H139AD, &H139AE, &H139AF,
            &H139B0, &H139B1, &H15BA8, &H15F90, &H15F91, &H15F92, &H15F93, &H15F94, &H15F95,
            &H15FF4, &H15FF5, &H15FF6, &H15FF7, &H15FF8, &H15FF9, &H16058, &H16059, &H16120,
            &H16184, &H182B8, &H186A0, &H186A1, &H186A2, &H186A3, &H186A4, &H186A5, &H186AB,
            &H186AC, &H186AD, &H186AE, &H186AF, &H186B5, &H186B6, &H186B7, &H186B8, &H186B9,
            &H186BA, &H186BB, &H186BC, &H186BD, &H186BE, &H186BF, &H186C0, &H186C1, &H186C2,
            &H186C3, &H186C9, &H186CA, &H186CB, &H186CC, &H186CD, &H186D3, &H186D4, &H186D5,
            &H186D6, &H186D7, &H18704, &H18705, &H18706, &H18707, &H18708, &H18709, &H1870A,
            &H1870B, &H1870C, &H1870D, &H1870E, &H1870F, &H18710, &H18711, &H18712, &H18713,
            &H18719, &H1871A, &H1871B, &H1871C, &H1871D, &H18723, &H18724, &H18725, &H18726,
            &H18727, &H1872D, &H1872E, &H1872F, &H18730, &H18731, &H18737, &H18738, &H18739,
            &H1873A, &H1873B, &H18741, &H18742, &H18743, &H18744, &H18745, &H18768, &H18769,
            &H1876A, &H1876B, &H1876C, &H1876D, &H187CC, &H1A9C8, &H1FBD0, &H1FBD1, &H1FBD2,
            &H1FBD3, &H1FBD4, &H1FBD5, &H1FBD6, &H1FBD7, &H1FBD8, &H1FBD9, &H1FBDA, &H1FBDB,
            &H1FBDC, &H1FBDD, &H1FBDE, &H1FBDF, &H1FBE5, &H1FBE6, &H1FBE7, &H1FBE8, &H1FBE9,
            &H1FBEF, &H1FBF0, &H1FBF1, &H1FBF2, &H1FBF3, &H1FC34, &H1FC35, &H1FC36, &H1FC37,
            &H1FC38, &H1FC39, &H1FC3A, &H1FC3B, &H1FC3C, &H1FC3D, &H1FC3E, &H1FC3F, &H1FC40,
            &H1FC41, &H1FC42, &H1FC43, &H1FC49, &H1FC4A, &H1FC4B, &H1FC4C, &H1FC4D, &H1FC53,
            &H1FC54, &H1FC55, &H1FC56, &H1FC57, &H1FC98, &H1FC99, &H1FC9A, &H1FC9B, &H1FC9C,
            &H1FC9D, &H1FC9E, &H1FC9F, &H1FCA0, &H1FCA1, &H1FCA2, &H1FCA3, &H1FCA4, &H1FCA5,
            &H1FCA6, &H1FCA7, &H1FCAD, &H1FCAE, &H1FCAF, &H1FCB0, &H1FCB1, &H1FCB7, &H1FCB8,
            &H1FCB9, &H1FCBA, &H1FCBB, &H1FCFC, &H1FCFD, &H1FCFE, &H1FCFF, &H1FD00, &H1FD01,
            &H1FD02, &H1FD03, &H1FD04, &H1FD05, &H1FD06, &H1FD07, &H1FD08, &H1FD09, &H1FD0A,
            &H1FD0B, &H1FD11, &H1FD12, &H1FD13, &H1FD14, &H1FD15, &H1FD1B, &H1FD1C, &H1FD1D,
            &H1FD1E, &H1FD1F, &H1FD60, &H1FD61, &H1FD62, &H1FD63, &H1FD64, &H1FD65, &H1FDC4,
            &H1FDC5, &H1FDC6, &H1FDC7, &H21EF8, &H222E0, &H22344, &H223A8, &H24608, &H249F0,
            &H249F1, &H249F2, &H249F3, &H249F4, &H249F5, &H249F6, &H249F7, &H249F8, &H249F9,
            &H249FA, &H249FB, &H249FC, &H249FD, &H249FE, &H249FF, &H24A05, &H24A06, &H24A07,
            &H24A08, &H24A09, &H24A54, &H24AB8, &H24AB9, &H24ABA, &H24ABB, &H24ABC, &H24ABD,
            &H24ABE, &H24ABF, &H24AC0, &H24AC1, &H24AC2, &H24AC3, &H24AC4, &H24AC5, &H24AC6,
            &H24AC7, &H24ACD, &H24ACE, &H24ACF, &H24AD0, &H24AD1, &H24B1C, &H24B1D, &H24B1E,
            &H24B1F, &H24B20, &H24B21, &H24B22, &H24B23, &H24B24, &H24B25, &H24B26, &H24B27,
            &H24B28, &H24B29, &H24B2A, &H24B2B, &H24B31, &H24B32, &H24B33, &H24B34, &H24B35,
            &H24B80, &H24B81, &H24B82, &H24B83, &H24B84, &H24B85, &H24B8B, &H24B8C, &H24B8D,
            &H24B8E, &H24B8F, &H24BE4, &H24BE5, &H24BE6, &H24BE7, &H24BE8, &H24BE9, &H24BEA,
            &H24BEB, &H24BEC, &H24BED, &H24BEE, &H24BEF, &H24BF0, &H24BF1, &H24BF2, &H24BF3,
            &H24BF9, &H24BFA, &H24BFB, &H24BFC, &H24BFD, &H24C48, &H24C49, &H24C4A, &H24C4B,
            &H24C4C, &H24C4D, &H24CAC, &H24CAD, &H24CAE, &H24CAF, &H24CB0, &H24CB1, &H24D10,
            &H24D11, &H24D12, &H24D13, &H24D14, &H24D15, &H24D16, &H24D17, &H24D18, &H24D19,
            &H24D1A, &H24D25, &H24D26, &H24D27, &H24D28, &H24D29, &H24D74, &H24D75, &H24D76,
            &H24D77, &H24D78, &H24D79, &H24D7A, &H24D7B, &H24D7C, &H24D7D, &H24D7E, &H24D7F,
            &H24D80, &H24D81, &H24D82, &H24D83, &H24D89, &H24D8A, &H24D8B, &H24D8C, &H24D8D,
            &H24DD8, &H24E3C, &H24E3D, &H24E3E, &H24E3F, &H24E40, &H24E41, &H24EA0, &H24EA1,
            &H24EA2, &H24EA3, &H24EA4, &H24EA5, &H24F04, &H24F05, &H24F06, &H24F07, &H24F08,
            &H24F09, &H24F0A, &H24F0B, &H24F0C, &H24F0D, &H24F0E, &H24F19, &H24F1A, &H24F1B,
            &H24F1C, &H24F1D, &H24F68, &H24F69, &H24F6A, &H24F6B, &H24F6C, &H24F6D, &H24F6E,
            &H24F6F, &H24F70, &H24F71, &H24F72, &H24F7D, &H24F7E, &H24F7F, &H24F80, &H24F81,
            &H24FCC, &H26D18, &H27100, &H27164, &H271C8, &H2722C, &H27290, &H272F4, &H27358,
            &H273BC, &H27420, &H29428, &H29810, &H29874, &H298D8, &H2993C, &HFFFFFFFF&}

        cllArmor = {&H186A0, &H18704, &H18768, &H187CC, &H18830, &H18894, &H188F8, &H1895C, &H189C0,
                    &H18A24, &H18A88, &H18AEC, &H18C18, &H18D44, &H18DA8, &H18E0C, &H18E70, &H18ED4,
                    &H2BF20, &H2E630, &H2E694, &H2E6F8, &H2E75C, &H30D40, &H30DA4, &H30E08, &H30E6C,
                    &H30ED0, &H30F34, &H30F98, &H30FFC, &H31060, &H310C4, &H31128, &H3118C, &H311F0,
                    &H312B8, &H313E4, &H31448, &H314AC, &H31510, &H31574, &H46CD0, &H46D34, &H46D98,
                    &H46DFC, &H493E0, &H49444, &H494A8, &H4950C, &H49570, &H495D4, &H49638, &H4969C,
                    &H49700, &H49764, &H497C8, &H4982C, &H49890, &H49958, &H499BC, &H49A84, &H49AE8,
                    &H49B4C, &H49BB0, &H49C14, &H5F370, &H5F3D4, &H5F438, &H5F49C, &H61A80, &H61AE4,
                    &H61B48, &H61BAC, &H61C10, &H61C74, &H61CD8, &H61D3C, &H61DA0, &H61E04, &H61E68,
                    &H61ECC, &H61F30, &H61FF8, &H6205C, &H62188, &H621EC, &H62250, &H622B4, &H77A10,
                    &H77A74, &H77AD8, &H77B3C, &HFFFFFFFF&}

        cllItems = {&H6, &H7, &H8, &H9, &HA, &HB, &HC, &HD, &HE, &HF, &H10, &H11, &H12, &H13, &H14,
                    &H15, &H16, &H17, &H18, &H19, &H1A, &H1B, &H1C, &H1D, &H1E, &H1F, &H20, &H21,
                    &H22, &H23, &H24, &H25, &H26, &H27, &H28, &H29, &H2A, &H2B, &H2C, &H2D, &H63,
                    &H3E8, &H3E9, &H3EA, &H3EB, &H3EC, &H3ED, &H3EE, &H3EF, &H3F0, &H3F1, &H3F2,
                    &H3F3, &H3F4, &H3F5, &H3F6, &H3F7, &H3F8, &H3F9, &H3FA, &H3FC, &H3FD, &H3FE,
                    &H3FF, &H400, &H401, &H402, &H403, &H404, &H405, &H406, &H407, &H408, &H409,
                    &H7D0, &H7D1, &H7D2, &H7D3, &H7D4, &H7D5, &H7D6, &H7D7, &H7DC, &H7DD, &H7DE,
                    &H7DF, &H7E0, &H7E1, &H7E5, &H7E6, &H7E7, &H7E8, &H7E9, &H7EA, &H7EB, &H7EC,
                    &H7ED, &H7EE, &H7EF, &H7F0, &H7F1, &H7F2, &H7F3, &H7F4, &H7F5, &H7F6, &H7F7,
                    &H7F8, &H7F9, &H7FA, &H7FB, &H7FC, &H7FD, &H7FE, &H7FF, &H800, &H801, &H802,
                    &H806, &H807, &H808, &H809, &H2328, &H2329, &H232A, &H232B, &H232C, &H270B,
                    &H270C, &H270D, &H270E, &H270F, &HFFFFFFFF&}
    End Sub
    Sub InitWeaps(cmbbox As ComboBox)
        'TODO:  Someday, rebuild this in a sane list/array with proper matching ids.
        '....Some day.

        cmbbox.Items.Clear()
        cmbbox.Items.Add("通用触媒（调试用/魔法与奇迹通用）")
        cmbbox.Items.Add("通用触媒（菜单占位）")
        cmbbox.Items.Add("匕首")
        cmbbox.Items.Add("匕首+1")
        cmbbox.Items.Add("匕首+2")
        cmbbox.Items.Add("匕首+3")
        cmbbox.Items.Add("匕首+4")
        cmbbox.Items.Add("匕首+5")
        cmbbox.Items.Add("匕首+6")
        cmbbox.Items.Add("匕首+7")
        cmbbox.Items.Add("匕首+8")
        cmbbox.Items.Add("匕首+9")
        cmbbox.Items.Add("匕首+10")
        cmbbox.Items.Add("优质匕首+1")
        cmbbox.Items.Add("优质匕首+2")
        cmbbox.Items.Add("优质匕首+3")
        cmbbox.Items.Add("优质匕首+4")
        cmbbox.Items.Add("优质匕首+5")
        cmbbox.Items.Add("水银匕首+1")
        cmbbox.Items.Add("水银匕首+2")
        cmbbox.Items.Add("水银匕首+3")
        cmbbox.Items.Add("水银匕首+4")
        cmbbox.Items.Add("水银匕首+5")
        cmbbox.Items.Add("锋利匕首+1")
        cmbbox.Items.Add("锋利匕首+2")
        cmbbox.Items.Add("锋利匕首+3")
        cmbbox.Items.Add("锋利匕首+4")
        cmbbox.Items.Add("锋利匕首+5")
        cmbbox.Items.Add("致命匕首+1")
        cmbbox.Items.Add("致命匕首+2")
        cmbbox.Items.Add("致命匕首+3")
        cmbbox.Items.Add("致命匕首+4")
        cmbbox.Items.Add("致命匕首+5")
        cmbbox.Items.Add("弦月匕首+1")
        cmbbox.Items.Add("弦月匕首+2")
        cmbbox.Items.Add("弦月匕首+3")
        cmbbox.Items.Add("弦月匕首+4")
        cmbbox.Items.Add("弦月匕首+5")
        cmbbox.Items.Add("格挡匕首")
        cmbbox.Items.Add("格挡匕首+1")
        cmbbox.Items.Add("格挡匕首+2")
        cmbbox.Items.Add("格挡匕首+3")
        cmbbox.Items.Add("格挡匕首+4")
        cmbbox.Items.Add("格挡匕首+5")
        cmbbox.Items.Add("格挡匕首+6")
        cmbbox.Items.Add("格挡匕首+7")
        cmbbox.Items.Add("格挡匕首+8")
        cmbbox.Items.Add("格挡匕首+9")
        cmbbox.Items.Add("格挡匕首+10")
        cmbbox.Items.Add("优质格挡匕首+1")
        cmbbox.Items.Add("优质格挡匕首+2")
        cmbbox.Items.Add("优质格挡匕首+3")
        cmbbox.Items.Add("优质格挡匕首+4")
        cmbbox.Items.Add("优质格挡匕首+5")
        cmbbox.Items.Add("水银格挡匕首+1")
        cmbbox.Items.Add("水银格挡匕首+2")
        cmbbox.Items.Add("水银格挡匕首+3")
        cmbbox.Items.Add("水银格挡匕首+4")
        cmbbox.Items.Add("水银格挡匕首+5")
        cmbbox.Items.Add("致命格挡匕首+1")
        cmbbox.Items.Add("致命格挡匕首+2")
        cmbbox.Items.Add("致命格挡匕首+3")
        cmbbox.Items.Add("致命格挡匕首+4")
        cmbbox.Items.Add("致命格挡匕首+5")
        cmbbox.Items.Add("锋利格挡匕首+1")
        cmbbox.Items.Add("锋利格挡匕首+2")
        cmbbox.Items.Add("锋利格挡匕首+3")
        cmbbox.Items.Add("锋利格挡匕首+4")
        cmbbox.Items.Add("锋利格挡匕首+5")
        cmbbox.Items.Add("弦月格挡匕首+1")
        cmbbox.Items.Add("弦月格挡匕首+2")
        cmbbox.Items.Add("弦月格挡匕首+3")
        cmbbox.Items.Add("弦月格挡匕首+4")
        cmbbox.Items.Add("弦月格挡匕首+5")
        cmbbox.Items.Add("破甲剑")
        cmbbox.Items.Add("破甲剑+1")
        cmbbox.Items.Add("破甲剑+2")
        cmbbox.Items.Add("破甲剑+3")
        cmbbox.Items.Add("破甲剑+4")
        cmbbox.Items.Add("破甲剑+5")
        cmbbox.Items.Add("破甲剑+6")
        cmbbox.Items.Add("破甲剑+7")
        cmbbox.Items.Add("破甲剑+8")
        cmbbox.Items.Add("破甲剑+9")
        cmbbox.Items.Add("破甲剑+10")
        cmbbox.Items.Add("优质破甲剑+1")
        cmbbox.Items.Add("优质破甲剑+2")
        cmbbox.Items.Add("优质破甲剑+3")
        cmbbox.Items.Add("优质破甲剑+4")
        cmbbox.Items.Add("优质破甲剑+5")
        cmbbox.Items.Add("水银破甲剑+1")
        cmbbox.Items.Add("水银破甲剑+2")
        cmbbox.Items.Add("水银破甲剑+3")
        cmbbox.Items.Add("水银破甲剑+4")
        cmbbox.Items.Add("水银破甲剑+5")
        cmbbox.Items.Add("致命破甲剑+1")
        cmbbox.Items.Add("致命破甲剑+2")
        cmbbox.Items.Add("致命破甲剑+3")
        cmbbox.Items.Add("致命破甲剑+4")
        cmbbox.Items.Add("致命破甲剑+5")
        cmbbox.Items.Add("锋利破甲剑+1")
        cmbbox.Items.Add("锋利破甲剑+2")
        cmbbox.Items.Add("锋利破甲剑+3")
        cmbbox.Items.Add("锋利破甲剑+4")
        cmbbox.Items.Add("锋利破甲剑+5")
        cmbbox.Items.Add("弦月破甲剑+1")
        cmbbox.Items.Add("弦月破甲剑+2")
        cmbbox.Items.Add("弦月破甲剑+3")
        cmbbox.Items.Add("弦月破甲剑+4")
        cmbbox.Items.Add("弦月破甲剑+5")
        cmbbox.Items.Add("婴儿之爪")
        cmbbox.Items.Add("婴儿之爪+1")
        cmbbox.Items.Add("婴儿之爪+2")
        cmbbox.Items.Add("婴儿之爪+3")
        cmbbox.Items.Add("婴儿之爪+4")
        cmbbox.Items.Add("婴儿之爪+5")
        cmbbox.Items.Add("格里短剑")
        cmbbox.Items.Add("格里短剑+1")
        cmbbox.Items.Add("格里短剑+2")
        cmbbox.Items.Add("格里短剑+3")
        cmbbox.Items.Add("格里短剑+4")
        cmbbox.Items.Add("格里短剑+5")
        cmbbox.Items.Add("克里斯之刃")
        cmbbox.Items.Add("克里斯之刃+1")
        cmbbox.Items.Add("克里斯之刃+2")
        cmbbox.Items.Add("克里斯之刃+3")
        cmbbox.Items.Add("克里斯之刃+4")
        cmbbox.Items.Add("克里斯之刃+5")
        cmbbox.Items.Add("暗杀匕首")
        cmbbox.Items.Add("暗杀匕首+1")
        cmbbox.Items.Add("暗杀匕首+2")
        cmbbox.Items.Add("暗杀匕首+3")
        cmbbox.Items.Add("暗杀匕首+4")
        cmbbox.Items.Add("暗杀匕首+5")
        cmbbox.Items.Add("暗杀匕首+6")
        cmbbox.Items.Add("暗杀匕首+7")
        cmbbox.Items.Add("暗杀匕首+8")
        cmbbox.Items.Add("暗杀匕首+9")
        cmbbox.Items.Add("暗杀匕首+10")
        cmbbox.Items.Add("锋利暗杀匕首+1")
        cmbbox.Items.Add("锋利暗杀匕首+2")
        cmbbox.Items.Add("锋利暗杀匕首+3")
        cmbbox.Items.Add("锋利暗杀匕首+4")
        cmbbox.Items.Add("锋利暗杀匕首+5")
        cmbbox.Items.Add("撕裂匕首+1")
        cmbbox.Items.Add("撕裂匕首+2")
        cmbbox.Items.Add("撕裂匕首+3")
        cmbbox.Items.Add("弦月暗杀匕首+1")
        cmbbox.Items.Add("弦月暗杀匕首+2")
        cmbbox.Items.Add("弦月暗杀匕首+3")
        cmbbox.Items.Add("弦月暗杀匕首+4")
        cmbbox.Items.Add("弦月暗杀匕首+5")
        cmbbox.Items.Add("优质暗杀匕首+1")
        cmbbox.Items.Add("优质暗杀匕首+2")
        cmbbox.Items.Add("优质暗杀匕首+3")
        cmbbox.Items.Add("优质暗杀匕首+4")
        cmbbox.Items.Add("优质暗杀匕首+5")
        cmbbox.Items.Add("水银暗杀匕首+1")
        cmbbox.Items.Add("水银暗杀匕首+2")
        cmbbox.Items.Add("水银暗杀匕首+3")
        cmbbox.Items.Add("水银暗杀匕首+4")
        cmbbox.Items.Add("水银暗杀匕首+5")
        cmbbox.Items.Add("致命暗杀匕首+1")
        cmbbox.Items.Add("致命暗杀匕首+2")
        cmbbox.Items.Add("致命暗杀匕首+3")
        cmbbox.Items.Add("致命暗杀匕首+4")
        cmbbox.Items.Add("致命暗杀匕首+5")
        cmbbox.Items.Add("幽灵匕首（占位）")
        cmbbox.Items.Add("短剑")
        cmbbox.Items.Add("短剑+1")
        cmbbox.Items.Add("短剑+2")
        cmbbox.Items.Add("短剑+3")
        cmbbox.Items.Add("短剑+4")
        cmbbox.Items.Add("短剑+5")
        cmbbox.Items.Add("短剑+6")
        cmbbox.Items.Add("短剑+7")
        cmbbox.Items.Add("短剑+8")
        cmbbox.Items.Add("短剑+9")
        cmbbox.Items.Add("短剑+10")
        cmbbox.Items.Add("优质短剑+1")
        cmbbox.Items.Add("优质短剑+2")
        cmbbox.Items.Add("优质短剑+3")
        cmbbox.Items.Add("优质短剑+4")
        cmbbox.Items.Add("优质短剑+5")
        cmbbox.Items.Add("龙短剑+1")
        cmbbox.Items.Add("龙短剑+2")
        cmbbox.Items.Add("龙短剑+3")
        cmbbox.Items.Add("龙短剑+4")
        cmbbox.Items.Add("龙短剑+5")
        cmbbox.Items.Add("月光短剑+1")
        cmbbox.Items.Add("月光短剑+2")
        cmbbox.Items.Add("月光短剑+3")
        cmbbox.Items.Add("月光短剑+4")
        cmbbox.Items.Add("月光短剑+5")
        cmbbox.Items.Add("粉碎短剑+1")
        cmbbox.Items.Add("粉碎短剑+2")
        cmbbox.Items.Add("粉碎短剑+3")
        cmbbox.Items.Add("粉碎短剑+4")
        cmbbox.Items.Add("粉碎短剑+5")
        cmbbox.Items.Add("神圣短剑+1")
        cmbbox.Items.Add("神圣短剑+2")
        cmbbox.Items.Add("神圣短剑+3")
        cmbbox.Items.Add("神圣短剑+4")
        cmbbox.Items.Add("神圣短剑+5")
        cmbbox.Items.Add("阔剑")
        cmbbox.Items.Add("阔剑+1")
        cmbbox.Items.Add("阔剑+2")
        cmbbox.Items.Add("阔剑+3")
        cmbbox.Items.Add("阔剑+4")
        cmbbox.Items.Add("阔剑+5")
        cmbbox.Items.Add("阔剑+6")
        cmbbox.Items.Add("阔剑+7")
        cmbbox.Items.Add("阔剑+8")
        cmbbox.Items.Add("阔剑+9")
        cmbbox.Items.Add("阔剑+10")
        cmbbox.Items.Add("锋利阔剑+1")
        cmbbox.Items.Add("锋利阔剑+2")
        cmbbox.Items.Add("锋利阔剑+3")
        cmbbox.Items.Add("锋利阔剑+4")
        cmbbox.Items.Add("锋利阔剑+5")
        cmbbox.Items.Add("撕裂阔剑+1")
        cmbbox.Items.Add("撕裂阔剑+2")
        cmbbox.Items.Add("撕裂阔剑+3")
        cmbbox.Items.Add("撕裂阔剑+4")
        cmbbox.Items.Add("撕裂阔剑+5")
        cmbbox.Items.Add("弦月阔剑+1")
        cmbbox.Items.Add("弦月阔剑+2")
        cmbbox.Items.Add("弦月阔剑+3")
        cmbbox.Items.Add("弦月阔剑+4")
        cmbbox.Items.Add("弦月阔剑+5")
        cmbbox.Items.Add("优质阔剑+1")
        cmbbox.Items.Add("优质阔剑+2")
        cmbbox.Items.Add("优质阔剑+3")
        cmbbox.Items.Add("优质阔剑+4")
        cmbbox.Items.Add("优质阔剑+5")
        cmbbox.Items.Add("水银阔剑+1")
        cmbbox.Items.Add("水银阔剑+2")
        cmbbox.Items.Add("水银阔剑+3")
        cmbbox.Items.Add("水银阔剑+4")
        cmbbox.Items.Add("水银阔剑+5")
        cmbbox.Items.Add("月光阔剑+1")
        cmbbox.Items.Add("月光阔剑+2")
        cmbbox.Items.Add("月光阔剑+3")
        cmbbox.Items.Add("月光阔剑+4")
        cmbbox.Items.Add("月光阔剑+5")
        cmbbox.Items.Add("长剑")
        cmbbox.Items.Add("长剑+1")
        cmbbox.Items.Add("长剑+2")
        cmbbox.Items.Add("长剑+3")
        cmbbox.Items.Add("长剑+4")
        cmbbox.Items.Add("长剑+5")
        cmbbox.Items.Add("长剑+6")
        cmbbox.Items.Add("长剑+7")
        cmbbox.Items.Add("长剑+8")
        cmbbox.Items.Add("长剑+9")
        cmbbox.Items.Add("长剑+10")
        cmbbox.Items.Add("优质长剑+1")
        cmbbox.Items.Add("优质长剑+2")
        cmbbox.Items.Add("优质长剑+3")
        cmbbox.Items.Add("优质长剑+4")
        cmbbox.Items.Add("优质长剑+5")
        cmbbox.Items.Add("龙长剑+1")
        cmbbox.Items.Add("龙长剑+2")
        cmbbox.Items.Add("龙长剑+3")
        cmbbox.Items.Add("龙长剑+4")
        cmbbox.Items.Add("龙长剑+5")
        cmbbox.Items.Add("月光长剑+1")
        cmbbox.Items.Add("月光长剑+2")
        cmbbox.Items.Add("月光长剑+3")
        cmbbox.Items.Add("月光长剑+4")
        cmbbox.Items.Add("月光长剑+5")
        cmbbox.Items.Add("粉碎长剑+1")
        cmbbox.Items.Add("粉碎长剑+2")
        cmbbox.Items.Add("粉碎长剑+3")
        cmbbox.Items.Add("粉碎长剑+4")
        cmbbox.Items.Add("粉碎长剑+5")
        cmbbox.Items.Add("神圣长剑+1")
        cmbbox.Items.Add("神圣长剑+2")
        cmbbox.Items.Add("神圣长剑+3")
        cmbbox.Items.Add("神圣长剑+4")
        cmbbox.Items.Add("神圣长剑+5")
        cmbbox.Items.Add("焰形剑")
        cmbbox.Items.Add("焰形剑+1")
        cmbbox.Items.Add("焰形剑+2")
        cmbbox.Items.Add("焰形剑+3")
        cmbbox.Items.Add("焰形剑+4")
        cmbbox.Items.Add("焰形剑+5")
        cmbbox.Items.Add("焰形剑+6")
        cmbbox.Items.Add("焰形剑+7")
        cmbbox.Items.Add("焰形剑+8")
        cmbbox.Items.Add("焰形剑+9")
        cmbbox.Items.Add("焰形剑+10")
        cmbbox.Items.Add("锋利焰形剑+1")
        cmbbox.Items.Add("锋利焰形剑+2")
        cmbbox.Items.Add("锋利焰形剑+3")
        cmbbox.Items.Add("锋利焰形剑+4")
        cmbbox.Items.Add("锋利焰形剑+5")
        cmbbox.Items.Add("撕裂焰形剑+1")
        cmbbox.Items.Add("撕裂焰形剑+2")
        cmbbox.Items.Add("撕裂焰形剑+3")
        cmbbox.Items.Add("撕裂焰形剑+4")
        cmbbox.Items.Add("撕裂焰形剑+5")
        cmbbox.Items.Add("弦月焰形剑+1")
        cmbbox.Items.Add("弦月焰形剑+2")
        cmbbox.Items.Add("弦月焰形剑+3")
        cmbbox.Items.Add("弦月焰形剑+4")
        cmbbox.Items.Add("弦月焰形剑+5")
        cmbbox.Items.Add("优质焰形剑+1")
        cmbbox.Items.Add("优质焰形剑+2")
        cmbbox.Items.Add("优质焰形剑+3")
        cmbbox.Items.Add("优质焰形剑+4")
        cmbbox.Items.Add("优质焰形剑+5")
        cmbbox.Items.Add("水银焰形剑+1")
        cmbbox.Items.Add("水银焰形剑+2")
        cmbbox.Items.Add("水银焰形剑+3")
        cmbbox.Items.Add("水银焰形剑+4")
        cmbbox.Items.Add("水银焰形剑+5")
        cmbbox.Items.Add("月光焰形剑+1")
        cmbbox.Items.Add("月光焰形剑+2")
        cmbbox.Items.Add("月光焰形剑+3")
        cmbbox.Items.Add("月光焰形剑+4")
        cmbbox.Items.Add("月光焰形剑+5")
        cmbbox.Items.Add("混种剑")
        cmbbox.Items.Add("混种剑+1")
        cmbbox.Items.Add("混种剑+2")
        cmbbox.Items.Add("混种剑+3")
        cmbbox.Items.Add("混种剑+4")
        cmbbox.Items.Add("混种剑+5")
        cmbbox.Items.Add("混种剑+6")
        cmbbox.Items.Add("混种剑+7")
        cmbbox.Items.Add("混种剑+8")
        cmbbox.Items.Add("混种剑+9")
        cmbbox.Items.Add("混种剑+10")
        cmbbox.Items.Add("优质混种剑+1")
        cmbbox.Items.Add("优质混种剑+2")
        cmbbox.Items.Add("优质混种剑+3")
        cmbbox.Items.Add("优质混种剑+4")
        cmbbox.Items.Add("优质混种剑+5")
        cmbbox.Items.Add("龙混种剑+1")
        cmbbox.Items.Add("龙混种剑+2")
        cmbbox.Items.Add("龙混种剑+3")
        cmbbox.Items.Add("龙混种剑+4")
        cmbbox.Items.Add("龙混种剑+5")
        cmbbox.Items.Add("月光混种剑+1")
        cmbbox.Items.Add("月光混种剑+2")
        cmbbox.Items.Add("月光混种剑+3")
        cmbbox.Items.Add("月光混种剑+4")
        cmbbox.Items.Add("月光混种剑+5")
        cmbbox.Items.Add("粉碎混种剑+1")
        cmbbox.Items.Add("粉碎混种剑+2")
        cmbbox.Items.Add("粉碎混种剑+3")
        cmbbox.Items.Add("粉碎混种剑+4")
        cmbbox.Items.Add("粉碎混种剑+5")
        cmbbox.Items.Add("神圣混种剑+1")
        cmbbox.Items.Add("神圣混种剑+2")
        cmbbox.Items.Add("神圣混种剑+3")
        cmbbox.Items.Add("神圣混种剑+4")
        cmbbox.Items.Add("神圣混种剑+5")
        cmbbox.Items.Add("大剑")
        cmbbox.Items.Add("大剑+1")
        cmbbox.Items.Add("大剑+2")
        cmbbox.Items.Add("大剑+3")
        cmbbox.Items.Add("大剑+4")
        cmbbox.Items.Add("大剑+5")
        cmbbox.Items.Add("大剑+6")
        cmbbox.Items.Add("大剑+7")
        cmbbox.Items.Add("大剑+8")
        cmbbox.Items.Add("大剑+9")
        cmbbox.Items.Add("大剑+10")
        cmbbox.Items.Add("优质大剑+1")
        cmbbox.Items.Add("优质大剑+2")
        cmbbox.Items.Add("优质大剑+3")
        cmbbox.Items.Add("优质大剑+4")
        cmbbox.Items.Add("优质大剑+5")
        cmbbox.Items.Add("龙大剑+1")
        cmbbox.Items.Add("龙大剑+2")
        cmbbox.Items.Add("龙大剑+3")
        cmbbox.Items.Add("龙大剑+4")
        cmbbox.Items.Add("龙大剑+5")
        cmbbox.Items.Add("月光大剑+1")
        cmbbox.Items.Add("月光大剑+2")
        cmbbox.Items.Add("月光大剑+3")
        cmbbox.Items.Add("月光大剑+4")
        cmbbox.Items.Add("月光大剑+5")
        cmbbox.Items.Add("粉碎大剑+1")
        cmbbox.Items.Add("粉碎大剑+2")
        cmbbox.Items.Add("粉碎大剑+3")
        cmbbox.Items.Add("粉碎大剑+4")
        cmbbox.Items.Add("粉碎大剑+5")
        cmbbox.Items.Add("神圣大剑+1")
        cmbbox.Items.Add("神圣大剑+2")
        cmbbox.Items.Add("神圣大剑+3")
        cmbbox.Items.Add("神圣大剑+4")
        cmbbox.Items.Add("神圣大剑+5")
        cmbbox.Items.Add("特大剑")
        cmbbox.Items.Add("特大剑+1")
        cmbbox.Items.Add("特大剑+2")
        cmbbox.Items.Add("特大剑+3")
        cmbbox.Items.Add("特大剑+4")
        cmbbox.Items.Add("特大剑+5")
        cmbbox.Items.Add("特大剑+6")
        cmbbox.Items.Add("特大剑+7")
        cmbbox.Items.Add("特大剑+8")
        cmbbox.Items.Add("特大剑+9")
        cmbbox.Items.Add("特大剑+10")
        cmbbox.Items.Add("优质特大剑+1")
        cmbbox.Items.Add("优质特大剑+2")
        cmbbox.Items.Add("优质特大剑+3")
        cmbbox.Items.Add("优质特大剑+4")
        cmbbox.Items.Add("优质特大剑+5")
        cmbbox.Items.Add("龙特大剑+1")
        cmbbox.Items.Add("龙特大剑+2")
        cmbbox.Items.Add("龙特大剑+3")
        cmbbox.Items.Add("龙特大剑+4")
        cmbbox.Items.Add("龙特大剑+5")
        cmbbox.Items.Add("月光特大剑+1")
        cmbbox.Items.Add("月光特大剑+2")
        cmbbox.Items.Add("月光特大剑+3")
        cmbbox.Items.Add("月光特大剑+4")
        cmbbox.Items.Add("月光特大剑+5")
        cmbbox.Items.Add("粉碎特大剑+1")
        cmbbox.Items.Add("粉碎特大剑+2")
        cmbbox.Items.Add("粉碎特大剑+3")
        cmbbox.Items.Add("粉碎特大剑+4")
        cmbbox.Items.Add("粉碎特大剑+5")
        cmbbox.Items.Add("神圣特大剑+1")
        cmbbox.Items.Add("神圣特大剑+2")
        cmbbox.Items.Add("神圣特大剑+3")
        cmbbox.Items.Add("神圣特大剑+4")
        cmbbox.Items.Add("神圣特大剑+5")
        cmbbox.Items.Add("龙碎骨锤")
        cmbbox.Items.Add("龙碎骨锤+1")
        cmbbox.Items.Add("龙碎骨锤+2")
        cmbbox.Items.Add("龙碎骨锤+3")
        cmbbox.Items.Add("龙碎骨锤+4")
        cmbbox.Items.Add("龙碎骨锤+5")
        cmbbox.Items.Add("符文之剑")
        cmbbox.Items.Add("符文之剑+1")
        cmbbox.Items.Add("符文之剑+2")
        cmbbox.Items.Add("符文之剑+3")
        cmbbox.Items.Add("符文之剑+4")
        cmbbox.Items.Add("符文之剑+5")
        cmbbox.Items.Add("魂剑布兰特")
        cmbbox.Items.Add("魔剑布兰特")
        cmbbox.Items.Add("暴风之王")
        cmbbox.Items.Add("暴风之王")
        cmbbox.Items.Add("暴风之王")
        cmbbox.Items.Add("暴风之王")
        cmbbox.Items.Add("暴风之王")
        cmbbox.Items.Add("暴风之王")
        cmbbox.Items.Add("暴风之王")
        cmbbox.Items.Add("暴风之王")
        cmbbox.Items.Add("骑士剑")
        cmbbox.Items.Add("骑士剑+1")
        cmbbox.Items.Add("骑士剑+2")
        cmbbox.Items.Add("骑士剑+3")
        cmbbox.Items.Add("骑士剑+4")
        cmbbox.Items.Add("骑士剑+5")
        cmbbox.Items.Add("骑士剑+6")
        cmbbox.Items.Add("骑士剑+7")
        cmbbox.Items.Add("骑士剑+8")
        cmbbox.Items.Add("骑士剑+9")
        cmbbox.Items.Add("骑士剑+10")
        cmbbox.Items.Add("优质骑士剑+1")
        cmbbox.Items.Add("优质骑士剑+2")
        cmbbox.Items.Add("优质骑士剑+3")
        cmbbox.Items.Add("优质骑士剑+4")
        cmbbox.Items.Add("优质骑士剑+5")
        cmbbox.Items.Add("龙骑士剑+1")
        cmbbox.Items.Add("龙骑士剑+2")
        cmbbox.Items.Add("龙骑士剑+3")
        cmbbox.Items.Add("龙骑士剑+4")
        cmbbox.Items.Add("龙骑士剑+5")
        cmbbox.Items.Add("月光骑士剑+1")
        cmbbox.Items.Add("月光骑士剑+2")
        cmbbox.Items.Add("月光骑士剑+3")
        cmbbox.Items.Add("月光骑士剑+4")
        cmbbox.Items.Add("月光骑士剑+5")
        cmbbox.Items.Add("粉碎骑士剑+1")
        cmbbox.Items.Add("粉碎骑士剑+2")
        cmbbox.Items.Add("粉碎骑士剑+3")
        cmbbox.Items.Add("粉碎骑士剑+4")
        cmbbox.Items.Add("粉碎骑士剑+5")
        cmbbox.Items.Add("神圣骑士剑+1")
        cmbbox.Items.Add("神圣骑士剑+2")
        cmbbox.Items.Add("神圣骑士剑+3")
        cmbbox.Items.Add("神圣骑士剑+4")
        cmbbox.Items.Add("神圣骑士剑+5")
        cmbbox.Items.Add("断裂之剑")
        cmbbox.Items.Add("北境权杖")
        cmbbox.Items.Add("北境权杖")
        cmbbox.Items.Add("大型月光大剑")
        cmbbox.Items.Add("大型月光大剑+1")
        cmbbox.Items.Add("大型月光大剑+2")
        cmbbox.Items.Add("大型月光大剑+3")
        cmbbox.Items.Add("大型月光大剑+4")
        cmbbox.Items.Add("大型月光大剑+5")
        cmbbox.Items.Add("蓝血之剑")
        cmbbox.Items.Add("穿透之剑")
        cmbbox.Items.Add("穿透之剑+1")
        cmbbox.Items.Add("穿透之剑+2")
        cmbbox.Items.Add("穿透之剑+3")
        cmbbox.Items.Add("穿透之剑+4")
        cmbbox.Items.Add("穿透之剑+5")
        cmbbox.Items.Add("莫里恩之刃")
        cmbbox.Items.Add("莫里恩之刃")
        cmbbox.Items.Add("莫里恩之刃")
        cmbbox.Items.Add("莫里恩之刃")
        cmbbox.Items.Add("莫里恩之刃")
        cmbbox.Items.Add("莫里恩之刃")
        cmbbox.Items.Add("幽灵剑（占位）")
        cmbbox.Items.Add("迅捷剑")
        cmbbox.Items.Add("迅捷剑+1")
        cmbbox.Items.Add("迅捷剑+2")
        cmbbox.Items.Add("迅捷剑+3")
        cmbbox.Items.Add("迅捷剑+4")
        cmbbox.Items.Add("迅捷剑+5")
        cmbbox.Items.Add("迅捷剑+6")
        cmbbox.Items.Add("迅捷剑+7")
        cmbbox.Items.Add("迅捷剑+8")
        cmbbox.Items.Add("迅捷剑+9")
        cmbbox.Items.Add("迅捷剑+10")
        cmbbox.Items.Add("优质迅捷剑+1")
        cmbbox.Items.Add("优质迅捷剑+2")
        cmbbox.Items.Add("优质迅捷剑+3")
        cmbbox.Items.Add("优质迅捷剑+4")
        cmbbox.Items.Add("优质迅捷剑+5")
        cmbbox.Items.Add("水银迅捷剑+1")
        cmbbox.Items.Add("水银迅捷剑+2")
        cmbbox.Items.Add("水银迅捷剑+3")
        cmbbox.Items.Add("水银迅捷剑+4")
        cmbbox.Items.Add("水银迅捷剑+5")
        cmbbox.Items.Add("致命迅捷剑+1")
        cmbbox.Items.Add("致命迅捷剑+2")
        cmbbox.Items.Add("致命迅捷剑+3")
        cmbbox.Items.Add("致命迅捷剑+4")
        cmbbox.Items.Add("致命迅捷剑+5")
        cmbbox.Items.Add("锋利迅捷剑+1")
        cmbbox.Items.Add("锋利迅捷剑+2")
        cmbbox.Items.Add("锋利迅捷剑+3")
        cmbbox.Items.Add("锋利迅捷剑+4")
        cmbbox.Items.Add("锋利迅捷剑+5")
        cmbbox.Items.Add("弦月迅捷剑+1")
        cmbbox.Items.Add("弦月迅捷剑+2")
        cmbbox.Items.Add("弦月迅捷剑+3")
        cmbbox.Items.Add("弦月迅捷剑+4")
        cmbbox.Items.Add("弦月迅捷剑+5")
        cmbbox.Items.Add("细身剑")
        cmbbox.Items.Add("细身剑+1")
        cmbbox.Items.Add("细身剑+2")
        cmbbox.Items.Add("细身剑+3")
        cmbbox.Items.Add("细身剑+4")
        cmbbox.Items.Add("细身剑+5")
        cmbbox.Items.Add("细身剑+6")
        cmbbox.Items.Add("细身剑+7")
        cmbbox.Items.Add("细身剑+8")
        cmbbox.Items.Add("细身剑+9")
        cmbbox.Items.Add("细身剑+10")
        cmbbox.Items.Add("优质细身剑+1")
        cmbbox.Items.Add("优质细身剑+2")
        cmbbox.Items.Add("优质细身剑+3")
        cmbbox.Items.Add("优质细身剑+4")
        cmbbox.Items.Add("优质细身剑+5")
        cmbbox.Items.Add("水银细身剑+1")
        cmbbox.Items.Add("水银细身剑+2")
        cmbbox.Items.Add("水银细身剑+3")
        cmbbox.Items.Add("水银细身剑+4")
        cmbbox.Items.Add("水银细身剑+5")
        cmbbox.Items.Add("致命细身剑+1")
        cmbbox.Items.Add("致命细身剑+2")
        cmbbox.Items.Add("致命细身剑+3")
        cmbbox.Items.Add("致命细身剑+4")
        cmbbox.Items.Add("致命细身剑+5")
        cmbbox.Items.Add("锋利细身剑+1")
        cmbbox.Items.Add("锋利细身剑+2")
        cmbbox.Items.Add("锋利细身剑+3")
        cmbbox.Items.Add("锋利细身剑+4")
        cmbbox.Items.Add("锋利细身剑+5")
        cmbbox.Items.Add("弦月细身剑+1")
        cmbbox.Items.Add("弦月细身剑+2")
        cmbbox.Items.Add("弦月细身剑+3")
        cmbbox.Items.Add("弦月细身剑+4")
        cmbbox.Items.Add("弦月细身剑+5")
        cmbbox.Items.Add("重剑迅捷剑")
        cmbbox.Items.Add("重剑迅捷剑+1")
        cmbbox.Items.Add("重剑迅捷剑+2")
        cmbbox.Items.Add("重剑迅捷剑+3")
        cmbbox.Items.Add("重剑迅捷剑+4")
        cmbbox.Items.Add("重剑迅捷剑+5")
        cmbbox.Items.Add("螺旋迅捷剑")
        cmbbox.Items.Add("螺旋迅捷剑+1")
        cmbbox.Items.Add("螺旋迅捷剑+2")
        cmbbox.Items.Add("螺旋迅捷剑+3")
        cmbbox.Items.Add("螺旋迅捷剑+4")
        cmbbox.Items.Add("螺旋迅捷剑+5")
        cmbbox.Items.Add("螺旋迅捷剑+6")
        cmbbox.Items.Add("螺旋迅捷剑+7")
        cmbbox.Items.Add("螺旋迅捷剑+8")
        cmbbox.Items.Add("螺旋迅捷剑+9")
        cmbbox.Items.Add("螺旋迅捷剑+10")
        cmbbox.Items.Add("优质螺旋迅捷剑+1")
        cmbbox.Items.Add("优质螺旋迅捷剑+2")
        cmbbox.Items.Add("优质螺旋迅捷剑+3")
        cmbbox.Items.Add("优质螺旋迅捷剑+4")
        cmbbox.Items.Add("优质螺旋迅捷剑+5")
        cmbbox.Items.Add("水银螺旋迅捷剑+1")
        cmbbox.Items.Add("水银螺旋迅捷剑+2")
        cmbbox.Items.Add("水银螺旋迅捷剑+3")
        cmbbox.Items.Add("水银螺旋迅捷剑+4")
        cmbbox.Items.Add("水银螺旋迅捷剑+5")
        cmbbox.Items.Add("致命螺旋迅捷剑+1")
        cmbbox.Items.Add("致命螺旋迅捷剑+2")
        cmbbox.Items.Add("致命螺旋迅捷剑+3")
        cmbbox.Items.Add("致命螺旋迅捷剑+4")
        cmbbox.Items.Add("致命螺旋迅捷剑+5")
        cmbbox.Items.Add("锋利螺旋迅捷剑+1")
        cmbbox.Items.Add("锋利螺旋迅捷剑+2")
        cmbbox.Items.Add("锋利螺旋迅捷剑+3")
        cmbbox.Items.Add("锋利螺旋迅捷剑+4")
        cmbbox.Items.Add("锋利螺旋迅捷剑+5")
        cmbbox.Items.Add("弦月螺旋迅捷剑+1")
        cmbbox.Items.Add("弦月螺旋迅捷剑+2")
        cmbbox.Items.Add("弦月螺旋迅捷剑+3")
        cmbbox.Items.Add("弦月螺旋迅捷剑+4")
        cmbbox.Items.Add("弦月螺旋迅捷剑+5")
        cmbbox.Items.Add("永苦之针")
        cmbbox.Items.Add("永苦之针")
        cmbbox.Items.Add("永苦之针")
        cmbbox.Items.Add("永苦之针")
        cmbbox.Items.Add("永苦之针")
        cmbbox.Items.Add("永苦之针")
        cmbbox.Items.Add("永苦之针")
        cmbbox.Items.Add("永苦之针")
        cmbbox.Items.Add("幽灵迅捷剑（占位）")
        cmbbox.Items.Add("曲刃刀")
        cmbbox.Items.Add("曲刃刀+1")
        cmbbox.Items.Add("曲刃刀+2")
        cmbbox.Items.Add("曲刃刀+3")
        cmbbox.Items.Add("曲刃刀+4")
        cmbbox.Items.Add("曲刃刀+5")
        cmbbox.Items.Add("曲刃刀+6")
        cmbbox.Items.Add("曲刃刀+7")
        cmbbox.Items.Add("曲刃刀+8")
        cmbbox.Items.Add("曲刃刀+9")
        cmbbox.Items.Add("曲刃刀+10")
        cmbbox.Items.Add("锋利曲刃刀+1")
        cmbbox.Items.Add("锋利曲刃刀+2")
        cmbbox.Items.Add("锋利曲刃刀+3")
        cmbbox.Items.Add("锋利曲刃刀+4")
        cmbbox.Items.Add("锋利曲刃刀+5")
        cmbbox.Items.Add("撕裂曲刃刀+1")
        cmbbox.Items.Add("撕裂曲刃刀+2")
        cmbbox.Items.Add("撕裂曲刃刀+3")
        cmbbox.Items.Add("撕裂曲刃刀+4")
        cmbbox.Items.Add("撕裂曲刃刀+5")
        cmbbox.Items.Add("弦月曲刃刀+1")
        cmbbox.Items.Add("弦月曲刃刀+2")
        cmbbox.Items.Add("弦月曲刃刀+3")
        cmbbox.Items.Add("弦月曲刃刀+4")
        cmbbox.Items.Add("弦月曲刃刀+5")
        cmbbox.Items.Add("优质曲刃刀+1")
        cmbbox.Items.Add("优质曲刃刀+2")
        cmbbox.Items.Add("优质曲刃刀+3")
        cmbbox.Items.Add("优质曲刃刀+4")
        cmbbox.Items.Add("优质曲刃刀+5")
        cmbbox.Items.Add("水银曲刃刀+1")
        cmbbox.Items.Add("水银曲刃刀+2")
        cmbbox.Items.Add("水银曲刃刀+3")
        cmbbox.Items.Add("水银曲刃刀+4")
        cmbbox.Items.Add("水银曲刃刀+5")
        cmbbox.Items.Add("月光曲刃刀+1")
        cmbbox.Items.Add("月光曲刃刀+2")
        cmbbox.Items.Add("月光曲刃刀+3")
        cmbbox.Items.Add("月光曲刃刀+4")
        cmbbox.Items.Add("月光曲刃刀+5")
        cmbbox.Items.Add("基利杰弯刀")
        cmbbox.Items.Add("基利杰弯刀+1")
        cmbbox.Items.Add("基利杰弯刀+2")
        cmbbox.Items.Add("基利杰弯刀+3")
        cmbbox.Items.Add("基利杰弯刀+4")
        cmbbox.Items.Add("基利杰弯刀+5")
        cmbbox.Items.Add("基利杰弯刀+6")
        cmbbox.Items.Add("基利杰弯刀+7")
        cmbbox.Items.Add("基利杰弯刀+8")
        cmbbox.Items.Add("基利杰弯刀+9")
        cmbbox.Items.Add("基利杰弯刀+10")
        cmbbox.Items.Add("锋利基利杰弯刀+1")
        cmbbox.Items.Add("锋利基利杰弯刀+2")
        cmbbox.Items.Add("锋利基利杰弯刀+3")
        cmbbox.Items.Add("锋利基利杰弯刀+4")
        cmbbox.Items.Add("锋利基利杰弯刀+5")
        cmbbox.Items.Add("撕裂基利杰弯刀+1")
        cmbbox.Items.Add("撕裂基利杰弯刀+2")
        cmbbox.Items.Add("撕裂基利杰弯刀+3")
        cmbbox.Items.Add("撕裂基利杰弯刀+4")
        cmbbox.Items.Add("撕裂基利杰弯刀+5")
        cmbbox.Items.Add("弦月基利杰弯刀+1")
        cmbbox.Items.Add("弦月基利杰弯刀+2")
        cmbbox.Items.Add("弦月基利杰弯刀+3")
        cmbbox.Items.Add("弦月基利杰弯刀+4")
        cmbbox.Items.Add("弦月基利杰弯刀+5")
        cmbbox.Items.Add("优质基利杰弯刀+1")
        cmbbox.Items.Add("优质基利杰弯刀+2")
        cmbbox.Items.Add("优质基利杰弯刀+3")
        cmbbox.Items.Add("优质基利杰弯刀+4")
        cmbbox.Items.Add("优质基利杰弯刀+5")
        cmbbox.Items.Add("水银基利杰弯刀+1")
        cmbbox.Items.Add("水银基利杰弯刀+2")
        cmbbox.Items.Add("水银基利杰弯刀+3")
        cmbbox.Items.Add("水银基利杰弯刀+4")
        cmbbox.Items.Add("水银基利杰弯刀+5")
        cmbbox.Items.Add("月光基利杰弯刀+1")
        cmbbox.Items.Add("月光基利杰弯刀+2")
        cmbbox.Items.Add("月光基利杰弯刀+3")
        cmbbox.Items.Add("月光基利杰弯刀+4")
        cmbbox.Items.Add("月光基利杰弯刀+5")
        cmbbox.Items.Add("沙贝尔弯刀")
        cmbbox.Items.Add("沙贝尔弯刀+1")
        cmbbox.Items.Add("沙贝尔弯刀+2")
        cmbbox.Items.Add("沙贝尔弯刀+3")
        cmbbox.Items.Add("沙贝尔弯刀+4")
        cmbbox.Items.Add("沙贝尔弯刀+5")
        cmbbox.Items.Add("沙贝尔弯刀+6")
        cmbbox.Items.Add("沙贝尔弯刀+7")
        cmbbox.Items.Add("沙贝尔弯刀+8")
        cmbbox.Items.Add("沙贝尔弯刀+9")
        cmbbox.Items.Add("沙贝尔弯刀+10")
        cmbbox.Items.Add("锋利沙贝尔弯刀+1")
        cmbbox.Items.Add("锋利沙贝尔弯刀+2")
        cmbbox.Items.Add("锋利沙贝尔弯刀+3")
        cmbbox.Items.Add("锋利沙贝尔弯刀+4")
        cmbbox.Items.Add("锋利沙贝尔弯刀+5")
        cmbbox.Items.Add("撕裂沙贝尔弯刀+1")
        cmbbox.Items.Add("撕裂沙贝尔弯刀+2")
        cmbbox.Items.Add("撕裂沙贝尔弯刀+3")
        cmbbox.Items.Add("撕裂沙贝尔弯刀+4")
        cmbbox.Items.Add("撕裂沙贝尔弯刀+5")
        cmbbox.Items.Add("优质沙贝尔弯刀+1")
        cmbbox.Items.Add("优质沙贝尔弯刀+2")
        cmbbox.Items.Add("优质沙贝尔弯刀+3")
        cmbbox.Items.Add("优质沙贝尔弯刀+4")
        cmbbox.Items.Add("优质沙贝尔弯刀+5")
        cmbbox.Items.Add("水银沙贝尔弯刀+1")
        cmbbox.Items.Add("水银沙贝尔弯刀+2")
        cmbbox.Items.Add("水银沙贝尔弯刀+3")
        cmbbox.Items.Add("水银沙贝尔弯刀+4")
        cmbbox.Items.Add("水银沙贝尔弯刀+5")
        cmbbox.Items.Add("月光沙贝尔弯刀+1")
        cmbbox.Items.Add("月光沙贝尔弯刀+2")
        cmbbox.Items.Add("月光沙贝尔弯刀+3")
        cmbbox.Items.Add("月光沙贝尔弯刀+4")
        cmbbox.Items.Add("月光沙贝尔弯刀+5")
        cmbbox.Items.Add("弦月沙贝尔弯刀+1")
        cmbbox.Items.Add("弦月沙贝尔弯刀+2")
        cmbbox.Items.Add("弦月沙贝尔弯刀+3")
        cmbbox.Items.Add("弦月沙贝尔弯刀+4")
        cmbbox.Items.Add("弦月沙贝尔弯刀+5")
        cmbbox.Items.Add("弯刀")
        cmbbox.Items.Add("弯刀+1")
        cmbbox.Items.Add("弯刀+2")
        cmbbox.Items.Add("弯刀+3")
        cmbbox.Items.Add("弯刀+4")
        cmbbox.Items.Add("弯刀+5")
        cmbbox.Items.Add("弯刀+6")
        cmbbox.Items.Add("弯刀+7")
        cmbbox.Items.Add("弯刀+8")
        cmbbox.Items.Add("弯刀+9")
        cmbbox.Items.Add("弯刀+10")
        cmbbox.Items.Add("锋利弯刀+1")
        cmbbox.Items.Add("锋利弯刀+2")
        cmbbox.Items.Add("锋利弯刀+3")
        cmbbox.Items.Add("锋利弯刀+4")
        cmbbox.Items.Add("锋利弯刀+5")
        cmbbox.Items.Add("撕裂弯刀+1")
        cmbbox.Items.Add("撕裂弯刀+2")
        cmbbox.Items.Add("撕裂弯刀+3")
        cmbbox.Items.Add("撕裂弯刀+4")
        cmbbox.Items.Add("撕裂弯刀+5")
        cmbbox.Items.Add("弦月弯刀+1")
        cmbbox.Items.Add("弦月弯刀+2")
        cmbbox.Items.Add("弦月弯刀+3")
        cmbbox.Items.Add("弦月弯刀+4")
        cmbbox.Items.Add("弦月弯刀+5")
        cmbbox.Items.Add("优质弯刀+1")
        cmbbox.Items.Add("优质弯刀+2")
        cmbbox.Items.Add("优质弯刀+3")
        cmbbox.Items.Add("优质弯刀+4")
        cmbbox.Items.Add("优质弯刀+5")
        cmbbox.Items.Add("水银弯刀+1")
        cmbbox.Items.Add("水银弯刀+2")
        cmbbox.Items.Add("水银弯刀+3")
        cmbbox.Items.Add("水银弯刀+4")
        cmbbox.Items.Add("水银弯刀+5")
        cmbbox.Items.Add("月光弯刀+1")
        cmbbox.Items.Add("月光弯刀+2")
        cmbbox.Items.Add("月光弯刀+3")
        cmbbox.Items.Add("月光弯刀+4")
        cmbbox.Items.Add("月光弯刀+5")
        cmbbox.Items.Add("打刀")
        cmbbox.Items.Add("打刀+1")
        cmbbox.Items.Add("打刀+2")
        cmbbox.Items.Add("打刀+3")
        cmbbox.Items.Add("打刀+4")
        cmbbox.Items.Add("打刀+5")
        cmbbox.Items.Add("打刀+6")
        cmbbox.Items.Add("打刀+7")
        cmbbox.Items.Add("打刀+8")
        cmbbox.Items.Add("打刀+9")
        cmbbox.Items.Add("打刀+10")
        cmbbox.Items.Add("锋利打刀+1")
        cmbbox.Items.Add("锋利打刀+2")
        cmbbox.Items.Add("锋利打刀+3")
        cmbbox.Items.Add("锋利打刀+4")
        cmbbox.Items.Add("锋利打刀+5")
        cmbbox.Items.Add("撕裂打刀+1")
        cmbbox.Items.Add("撕裂打刀+2")
        cmbbox.Items.Add("撕裂打刀+3")
        cmbbox.Items.Add("撕裂打刀+4")
        cmbbox.Items.Add("撕裂打刀+5")
        cmbbox.Items.Add("弦月打刀+1")
        cmbbox.Items.Add("弦月打刀+2")
        cmbbox.Items.Add("弦月打刀+3")
        cmbbox.Items.Add("弦月打刀+4")
        cmbbox.Items.Add("弦月打刀+5")
        cmbbox.Items.Add("优质打刀+1")
        cmbbox.Items.Add("优质打刀+2")
        cmbbox.Items.Add("优质打刀+3")
        cmbbox.Items.Add("优质打刀+4")
        cmbbox.Items.Add("优质打刀+5")
        cmbbox.Items.Add("水银打刀+1")
        cmbbox.Items.Add("水银打刀+2")
        cmbbox.Items.Add("水银打刀+3")
        cmbbox.Items.Add("水银打刀+4")
        cmbbox.Items.Add("水银打刀+5")
        cmbbox.Items.Add("月光打刀+1")
        cmbbox.Items.Add("月光打刀+2")
        cmbbox.Items.Add("月光打刀+3")
        cmbbox.Items.Add("月光打刀+4")
        cmbbox.Items.Add("月光打刀+5")
        cmbbox.Items.Add("无柄剑")
        cmbbox.Items.Add("无柄剑+1")
        cmbbox.Items.Add("无柄剑+2")
        cmbbox.Items.Add("无柄剑+3")
        cmbbox.Items.Add("无柄剑+4")
        cmbbox.Items.Add("无柄剑+5")
        cmbbox.Items.Add("致盲")
        cmbbox.Items.Add("致盲+1")
        cmbbox.Items.Add("致盲+2")
        cmbbox.Items.Add("致盲+3")
        cmbbox.Items.Add("致盲+4")
        cmbbox.Items.Add("致盲+5")
        cmbbox.Items.Add("魔法剑「真」")
        cmbbox.Items.Add("魔法剑「真」+1")
        cmbbox.Items.Add("魔法剑「真」+2")
        cmbbox.Items.Add("魔法剑「真」+3")
        cmbbox.Items.Add("魔法剑「真」+4")
        cmbbox.Items.Add("魔法剑「真」+5")
        cmbbox.Items.Add("大型探索大剑")
        cmbbox.Items.Add("大型探索大剑")
        cmbbox.Items.Add("大型探索大剑")
        cmbbox.Items.Add("大型探索大剑")
        cmbbox.Items.Add("大型探索大剑")
        cmbbox.Items.Add("大型探索大剑")
        cmbbox.Items.Add("大型探索大剑")
        cmbbox.Items.Add("大型探索大剑")
        cmbbox.Items.Add("大型探索大剑")
        cmbbox.Items.Add("幽灵弯刀（占位）")
        cmbbox.Items.Add("战斧")
        cmbbox.Items.Add("战斧+1")
        cmbbox.Items.Add("战斧+2")
        cmbbox.Items.Add("战斧+3")
        cmbbox.Items.Add("战斧+4")
        cmbbox.Items.Add("战斧+5")
        cmbbox.Items.Add("战斧+6")
        cmbbox.Items.Add("战斧+7")
        cmbbox.Items.Add("战斧+8")
        cmbbox.Items.Add("战斧+9")
        cmbbox.Items.Add("战斧+10")
        cmbbox.Items.Add("粉碎战斧+1")
        cmbbox.Items.Add("粉碎战斧+2")
        cmbbox.Items.Add("粉碎战斧+3")
        cmbbox.Items.Add("粉碎战斧+4")
        cmbbox.Items.Add("粉碎战斧+5")
        cmbbox.Items.Add("龙战斧+1")
        cmbbox.Items.Add("龙战斧+2")
        cmbbox.Items.Add("龙战斧+3")
        cmbbox.Items.Add("龙战斧+4")
        cmbbox.Items.Add("龙战斧+5")
        cmbbox.Items.Add("月光战斧+1")
        cmbbox.Items.Add("月光战斧+2")
        cmbbox.Items.Add("月光战斧+3")
        cmbbox.Items.Add("月光战斧+4")
        cmbbox.Items.Add("月光战斧+5")
        cmbbox.Items.Add("优质战斧+1")
        cmbbox.Items.Add("优质战斧+2")
        cmbbox.Items.Add("优质战斧+3")
        cmbbox.Items.Add("优质战斧+4")
        cmbbox.Items.Add("优质战斧+5")
        cmbbox.Items.Add("神圣战斧+1")
        cmbbox.Items.Add("神圣战斧+2")
        cmbbox.Items.Add("神圣战斧+3")
        cmbbox.Items.Add("神圣战斧+4")
        cmbbox.Items.Add("神圣战斧+5")
        cmbbox.Items.Add("大斧")
        cmbbox.Items.Add("大斧+1")
        cmbbox.Items.Add("大斧+2")
        cmbbox.Items.Add("大斧+3")
        cmbbox.Items.Add("大斧+4")
        cmbbox.Items.Add("大斧+5")
        cmbbox.Items.Add("大斧+6")
        cmbbox.Items.Add("大斧+7")
        cmbbox.Items.Add("大斧+8")
        cmbbox.Items.Add("大斧+9")
        cmbbox.Items.Add("大斧+10")
        cmbbox.Items.Add("粉碎大斧+1")
        cmbbox.Items.Add("粉碎大斧+2")
        cmbbox.Items.Add("粉碎大斧+3")
        cmbbox.Items.Add("粉碎大斧+4")
        cmbbox.Items.Add("粉碎大斧+5")
        cmbbox.Items.Add("龙大斧+1")
        cmbbox.Items.Add("龙大斧+2")
        cmbbox.Items.Add("龙大斧+3")
        cmbbox.Items.Add("龙大斧+4")
        cmbbox.Items.Add("龙大斧+5")
        cmbbox.Items.Add("月光大斧+1")
        cmbbox.Items.Add("月光大斧+2")
        cmbbox.Items.Add("月光大斧+3")
        cmbbox.Items.Add("月光大斧+4")
        cmbbox.Items.Add("月光大斧+5")
        cmbbox.Items.Add("优质大斧+1")
        cmbbox.Items.Add("优质大斧+2")
        cmbbox.Items.Add("优质大斧+3")
        cmbbox.Items.Add("优质大斧+4")
        cmbbox.Items.Add("优质大斧+5")
        cmbbox.Items.Add("神圣大斧+1")
        cmbbox.Items.Add("神圣大斧+2")
        cmbbox.Items.Add("神圣大斧+3")
        cmbbox.Items.Add("神圣大斧+4")
        cmbbox.Items.Add("神圣大斧+5")
        cmbbox.Items.Add("弦月斧")
        cmbbox.Items.Add("弦月斧+1")
        cmbbox.Items.Add("弦月斧+2")
        cmbbox.Items.Add("弦月斧+3")
        cmbbox.Items.Add("弦月斧+4")
        cmbbox.Items.Add("弦月斧+5")
        cmbbox.Items.Add("弦月斧+6")
        cmbbox.Items.Add("弦月斧+7")
        cmbbox.Items.Add("弦月斧+8")
        cmbbox.Items.Add("弦月斧+9")
        cmbbox.Items.Add("弦月斧+10")
        cmbbox.Items.Add("粉碎弦月斧+1")
        cmbbox.Items.Add("粉碎弦月斧+2")
        cmbbox.Items.Add("粉碎弦月斧+3")
        cmbbox.Items.Add("粉碎弦月斧+4")
        cmbbox.Items.Add("粉碎弦月斧+5")
        cmbbox.Items.Add("龙弦月斧+1")
        cmbbox.Items.Add("龙弦月斧+2")
        cmbbox.Items.Add("龙弦月斧+3")
        cmbbox.Items.Add("龙弦月斧+4")
        cmbbox.Items.Add("龙弦月斧+5")
        cmbbox.Items.Add("月光弦月斧+1")
        cmbbox.Items.Add("月光弦月斧+2")
        cmbbox.Items.Add("月光弦月斧+3")
        cmbbox.Items.Add("月光弦月斧+4")
        cmbbox.Items.Add("月光弦月斧+5")
        cmbbox.Items.Add("优质弦月斧+1")
        cmbbox.Items.Add("优质弦月斧+2")
        cmbbox.Items.Add("优质弦月斧+3")
        cmbbox.Items.Add("优质弦月斧+4")
        cmbbox.Items.Add("优质弦月斧+5")
        cmbbox.Items.Add("神圣弦月斧+1")
        cmbbox.Items.Add("神圣弦月斧+2")
        cmbbox.Items.Add("神圣弦月斧+3")
        cmbbox.Items.Add("神圣弦月斧+4")
        cmbbox.Items.Add("神圣弦月斧+5")
        cmbbox.Items.Add("断头台斧")
        cmbbox.Items.Add("断头台斧+1")
        cmbbox.Items.Add("断头台斧+2")
        cmbbox.Items.Add("断头台斧+3")
        cmbbox.Items.Add("断头台斧+4")
        cmbbox.Items.Add("断头台斧+5")
        cmbbox.Items.Add("断头台斧+6")
        cmbbox.Items.Add("断头台斧+7")
        cmbbox.Items.Add("断头台斧+8")
        cmbbox.Items.Add("断头台斧+9")
        cmbbox.Items.Add("断头台斧+10")
        cmbbox.Items.Add("粉碎断头台斧+1")
        cmbbox.Items.Add("粉碎断头台斧+2")
        cmbbox.Items.Add("粉碎断头台斧+3")
        cmbbox.Items.Add("粉碎断头台斧+4")
        cmbbox.Items.Add("粉碎断头台斧+5")
        cmbbox.Items.Add("龙断头台斧+1")
        cmbbox.Items.Add("龙断头台斧+2")
        cmbbox.Items.Add("龙断头台斧+3")
        cmbbox.Items.Add("龙断头台斧+4")
        cmbbox.Items.Add("龙断头台斧+5")
        cmbbox.Items.Add("月光断头台斧+1")
        cmbbox.Items.Add("月光断头台斧+2")
        cmbbox.Items.Add("月光断头台斧+3")
        cmbbox.Items.Add("月光断头台斧+4")
        cmbbox.Items.Add("月光断头台斧+5")
        cmbbox.Items.Add("优质断头台斧+1")
        cmbbox.Items.Add("优质断头台斧+2")
        cmbbox.Items.Add("优质断头台斧+3")
        cmbbox.Items.Add("优质断头台斧+4")
        cmbbox.Items.Add("优质断头台斧+5")
        cmbbox.Items.Add("神圣断头台斧+1")
        cmbbox.Items.Add("神圣断头台斧+2")
        cmbbox.Items.Add("神圣断头台斧+3")
        cmbbox.Items.Add("神圣断头台斧+4")
        cmbbox.Items.Add("神圣断头台斧+5")
        cmbbox.Items.Add("推土斧")
        cmbbox.Items.Add("推土斧")
        cmbbox.Items.Add("推土斧")
        cmbbox.Items.Add("推土斧")
        cmbbox.Items.Add("推土斧")
        cmbbox.Items.Add("幽灵手斧（占位）")
        cmbbox.Items.Add("木锤")
        cmbbox.Items.Add("粉碎木锤+1")
        cmbbox.Items.Add("粉碎木锤+2")
        cmbbox.Items.Add("粉碎木锤+3")
        cmbbox.Items.Add("粉碎木锤+4")
        cmbbox.Items.Add("粉碎木锤+5")
        cmbbox.Items.Add("神圣木锤+1")
        cmbbox.Items.Add("神圣木锤+2")
        cmbbox.Items.Add("神圣木锤+3")
        cmbbox.Items.Add("神圣木锤+4")
        cmbbox.Items.Add("神圣木锤+5")
        cmbbox.Items.Add("钉头锤")
        cmbbox.Items.Add("粉碎钉头锤+1")
        cmbbox.Items.Add("粉碎钉头锤+2")
        cmbbox.Items.Add("粉碎钉头锤+3")
        cmbbox.Items.Add("粉碎钉头锤+4")
        cmbbox.Items.Add("粉碎钉头锤+5")
        cmbbox.Items.Add("神圣钉头锤+1")
        cmbbox.Items.Add("神圣钉头锤+2")
        cmbbox.Items.Add("神圣钉头锤+3")
        cmbbox.Items.Add("神圣钉头锤+4")
        cmbbox.Items.Add("神圣钉头锤+5")
        cmbbox.Items.Add("钉头锤+1")
        cmbbox.Items.Add("钉头锤+2")
        cmbbox.Items.Add("钉头锤+3")
        cmbbox.Items.Add("钉头锤+4")
        cmbbox.Items.Add("钉头锤+5")
        cmbbox.Items.Add("钉头锤+6")
        cmbbox.Items.Add("钉头锤+7")
        cmbbox.Items.Add("钉头锤+8")
        cmbbox.Items.Add("钉头锤+9")
        cmbbox.Items.Add("钉头锤+10")
        cmbbox.Items.Add("优质钉头锤+1")
        cmbbox.Items.Add("优质钉头锤+2")
        cmbbox.Items.Add("优质钉头锤+3")
        cmbbox.Items.Add("优质钉头锤+4")
        cmbbox.Items.Add("优质钉头锤+5")
        cmbbox.Items.Add("龙钉头锤+1")
        cmbbox.Items.Add("龙钉头锤+2")
        cmbbox.Items.Add("龙钉头锤+3")
        cmbbox.Items.Add("龙钉头锤+4")
        cmbbox.Items.Add("龙钉头锤+5")
        cmbbox.Items.Add("月光钉头锤+1")
        cmbbox.Items.Add("月光钉头锤+2")
        cmbbox.Items.Add("月光钉头锤+3")
        cmbbox.Items.Add("月光钉头锤+4")
        cmbbox.Items.Add("月光钉头锤+5")
        cmbbox.Items.Add("战镐")
        cmbbox.Items.Add("战镐+1")
        cmbbox.Items.Add("战镐+2")
        cmbbox.Items.Add("战镐+3")
        cmbbox.Items.Add("战镐+4")
        cmbbox.Items.Add("战镐+5")
        cmbbox.Items.Add("战镐+6")
        cmbbox.Items.Add("战镐+7")
        cmbbox.Items.Add("战镐+8")
        cmbbox.Items.Add("战镐+9")
        cmbbox.Items.Add("战镐+10")
        cmbbox.Items.Add("优质战镐+1")
        cmbbox.Items.Add("优质战镐+2")
        cmbbox.Items.Add("优质战镐+3")
        cmbbox.Items.Add("优质战镐+4")
        cmbbox.Items.Add("优质战镐+5")
        cmbbox.Items.Add("水银战镐+1")
        cmbbox.Items.Add("水银战镐+2")
        cmbbox.Items.Add("水银战镐+3")
        cmbbox.Items.Add("水银战镐+4")
        cmbbox.Items.Add("水银战镐+5")
        cmbbox.Items.Add("锋利战镐+1")
        cmbbox.Items.Add("锋利战镐+2")
        cmbbox.Items.Add("锋利战镐+3")
        cmbbox.Items.Add("锋利战镐+4")
        cmbbox.Items.Add("锋利战镐+5")
        cmbbox.Items.Add("撕裂战镐+1")
        cmbbox.Items.Add("撕裂战镐+2")
        cmbbox.Items.Add("撕裂战镐+3")
        cmbbox.Items.Add("撕裂战镐+4")
        cmbbox.Items.Add("撕裂战镐+5")
        cmbbox.Items.Add("月光战镐+1")
        cmbbox.Items.Add("月光战镐+2")
        cmbbox.Items.Add("月光战镐+3")
        cmbbox.Items.Add("月光战镐+4")
        cmbbox.Items.Add("月光战镐+5")
        cmbbox.Items.Add("晨星锤")
        cmbbox.Items.Add("粉碎晨星锤+1")
        cmbbox.Items.Add("粉碎晨星锤+2")
        cmbbox.Items.Add("粉碎晨星锤+3")
        cmbbox.Items.Add("粉碎晨星锤+4")
        cmbbox.Items.Add("粉碎晨星锤+5")
        cmbbox.Items.Add("神圣晨星锤+1")
        cmbbox.Items.Add("神圣晨星锤+2")
        cmbbox.Items.Add("神圣晨星锤+3")
        cmbbox.Items.Add("神圣晨星锤+4")
        cmbbox.Items.Add("神圣晨星锤+5")
        cmbbox.Items.Add("晨星锤+1")
        cmbbox.Items.Add("晨星锤+2")
        cmbbox.Items.Add("晨星锤+3")
        cmbbox.Items.Add("晨星锤+4")
        cmbbox.Items.Add("晨星锤+5")
        cmbbox.Items.Add("晨星锤+6")
        cmbbox.Items.Add("晨星锤+7")
        cmbbox.Items.Add("晨星锤+8")
        cmbbox.Items.Add("晨星锤+9")
        cmbbox.Items.Add("晨星锤+10")
        cmbbox.Items.Add("优质晨星锤+1")
        cmbbox.Items.Add("优质晨星锤+2")
        cmbbox.Items.Add("优质晨星锤+3")
        cmbbox.Items.Add("优质晨星锤+4")
        cmbbox.Items.Add("优质晨星锤+5")
        cmbbox.Items.Add("龙晨星锤+1")
        cmbbox.Items.Add("龙晨星锤+2")
        cmbbox.Items.Add("龙晨星锤+3")
        cmbbox.Items.Add("龙晨星锤+4")
        cmbbox.Items.Add("龙晨星锤+5")
        cmbbox.Items.Add("月光晨星锤+1")
        cmbbox.Items.Add("月光晨星锤+2")
        cmbbox.Items.Add("月光晨星锤+3")
        cmbbox.Items.Add("月光晨星锤+4")
        cmbbox.Items.Add("月光晨星锤+5")
        cmbbox.Items.Add("大木锤")
        cmbbox.Items.Add("粉碎大木锤+1")
        cmbbox.Items.Add("粉碎大木锤+2")
        cmbbox.Items.Add("粉碎大木锤+3")
        cmbbox.Items.Add("粉碎大木锤+4")
        cmbbox.Items.Add("粉碎大木锤+5")
        cmbbox.Items.Add("神圣大木锤+1")
        cmbbox.Items.Add("神圣大木锤+2")
        cmbbox.Items.Add("神圣大木锤+3")
        cmbbox.Items.Add("神圣大木锤+4")
        cmbbox.Items.Add("神圣大木锤+5")
        cmbbox.Items.Add("布拉姆德")
        cmbbox.Items.Add("布拉姆德+1")
        cmbbox.Items.Add("布拉姆德+2")
        cmbbox.Items.Add("布拉姆德+3")
        cmbbox.Items.Add("布拉姆德+4")
        cmbbox.Items.Add("布拉姆德+5")
        cmbbox.Items.Add("镐")
        cmbbox.Items.Add("镐+1")
        cmbbox.Items.Add("镐+2")
        cmbbox.Items.Add("镐+3")
        cmbbox.Items.Add("镐+4")
        cmbbox.Items.Add("镐+5")
        cmbbox.Items.Add("镐+6")
        cmbbox.Items.Add("镐+7")
        cmbbox.Items.Add("镐+8")
        cmbbox.Items.Add("镐+9")
        cmbbox.Items.Add("镐+10")
        cmbbox.Items.Add("优质镐+1")
        cmbbox.Items.Add("优质镐+2")
        cmbbox.Items.Add("优质镐+3")
        cmbbox.Items.Add("优质镐+4")
        cmbbox.Items.Add("优质镐+5")
        cmbbox.Items.Add("水银镐+1")
        cmbbox.Items.Add("水银镐+2")
        cmbbox.Items.Add("水银镐+3")
        cmbbox.Items.Add("水银镐+4")
        cmbbox.Items.Add("水银镐+5")
        cmbbox.Items.Add("锋利镐+1")
        cmbbox.Items.Add("锋利镐+2")
        cmbbox.Items.Add("锋利镐+3")
        cmbbox.Items.Add("锋利镐+4")
        cmbbox.Items.Add("锋利镐+5")
        cmbbox.Items.Add("撕裂镐+1")
        cmbbox.Items.Add("撕裂镐+2")
        cmbbox.Items.Add("撕裂镐+3")
        cmbbox.Items.Add("撕裂镐+4")
        cmbbox.Items.Add("撕裂镐+5")
        cmbbox.Items.Add("月光镐+1")
        cmbbox.Items.Add("月光镐+2")
        cmbbox.Items.Add("月光镐+3")
        cmbbox.Items.Add("月光镐+4")
        cmbbox.Items.Add("月光镐+5")
        cmbbox.Items.Add("切肉斧")
        cmbbox.Items.Add("切肉斧")
        cmbbox.Items.Add("切肉斧")
        cmbbox.Items.Add("切肉斧")
        cmbbox.Items.Add("切肉斧")
        cmbbox.Items.Add("切肉斧")
        cmbbox.Items.Add("切肉斧")
        cmbbox.Items.Add("切肉斧")
        cmbbox.Items.Add("火把（无实际功能）")
        cmbbox.Items.Add("幽灵木锤（占位）")
        cmbbox.Items.Add("短枪")
        cmbbox.Items.Add("短枪+1")
        cmbbox.Items.Add("短枪+2")
        cmbbox.Items.Add("短枪+3")
        cmbbox.Items.Add("短枪+4")
        cmbbox.Items.Add("短枪+5")
        cmbbox.Items.Add("短枪+6")
        cmbbox.Items.Add("短枪+7")
        cmbbox.Items.Add("短枪+8")
        cmbbox.Items.Add("短枪+9")
        cmbbox.Items.Add("短枪+10")
        cmbbox.Items.Add("优质短枪+1")
        cmbbox.Items.Add("优质短枪+2")
        cmbbox.Items.Add("优质短枪+3")
        cmbbox.Items.Add("优质短枪+4")
        cmbbox.Items.Add("优质短枪+5")
        cmbbox.Items.Add("水银短枪+1")
        cmbbox.Items.Add("水银短枪+2")
        cmbbox.Items.Add("水银短枪+3")
        cmbbox.Items.Add("水银短枪+4")
        cmbbox.Items.Add("水银短枪+5")
        cmbbox.Items.Add("锋利短枪+1")
        cmbbox.Items.Add("锋利短枪+2")
        cmbbox.Items.Add("锋利短枪+3")
        cmbbox.Items.Add("锋利短枪+4")
        cmbbox.Items.Add("锋利短枪+5")
        cmbbox.Items.Add("致命短枪+1")
        cmbbox.Items.Add("致命短枪+2")
        cmbbox.Items.Add("致命短枪+3")
        cmbbox.Items.Add("致命短枪+4")
        cmbbox.Items.Add("致命短枪+5")
        cmbbox.Items.Add("月光短枪+1")
        cmbbox.Items.Add("月光短枪+2")
        cmbbox.Items.Add("月光短枪+3")
        cmbbox.Items.Add("月光短枪+4")
        cmbbox.Items.Add("月光短枪+5")
        cmbbox.Items.Add("翼枪")
        cmbbox.Items.Add("翼枪+1")
        cmbbox.Items.Add("翼枪+2")
        cmbbox.Items.Add("翼枪+3")
        cmbbox.Items.Add("翼枪+4")
        cmbbox.Items.Add("翼枪+5")
        cmbbox.Items.Add("翼枪+6")
        cmbbox.Items.Add("翼枪+7")
        cmbbox.Items.Add("翼枪+8")
        cmbbox.Items.Add("翼枪+9")
        cmbbox.Items.Add("翼枪+10")
        cmbbox.Items.Add("优质翼枪+1")
        cmbbox.Items.Add("优质翼枪+2")
        cmbbox.Items.Add("优质翼枪+3")
        cmbbox.Items.Add("优质翼枪+4")
        cmbbox.Items.Add("优质翼枪+5")
        cmbbox.Items.Add("水银翼枪+1")
        cmbbox.Items.Add("水银翼枪+2")
        cmbbox.Items.Add("水银翼枪+3")
        cmbbox.Items.Add("水银翼枪+4")
        cmbbox.Items.Add("水银翼枪+5")
        cmbbox.Items.Add("锋利翼枪+1")
        cmbbox.Items.Add("锋利翼枪+2")
        cmbbox.Items.Add("锋利翼枪+3")
        cmbbox.Items.Add("锋利翼枪+4")
        cmbbox.Items.Add("锋利翼枪+5")
        cmbbox.Items.Add("致命翼枪+1")
        cmbbox.Items.Add("致命翼枪+2")
        cmbbox.Items.Add("致命翼枪+3")
        cmbbox.Items.Add("致命翼枪+4")
        cmbbox.Items.Add("致命翼枪+5")
        cmbbox.Items.Add("月光翼枪+1")
        cmbbox.Items.Add("月光翼枪+2")
        cmbbox.Items.Add("月光翼枪+3")
        cmbbox.Items.Add("月光翼枪+4")
        cmbbox.Items.Add("月光翼枪+5")
        cmbbox.Items.Add("伊斯塔蕾")
        cmbbox.Items.Add("伊斯塔蕾+1")
        cmbbox.Items.Add("伊斯塔蕾+2")
        cmbbox.Items.Add("伊斯塔蕾+3")
        cmbbox.Items.Add("伊斯塔蕾+4")
        cmbbox.Items.Add("伊斯塔蕾+5")
        cmbbox.Items.Add("刮擦长枪")
        cmbbox.Items.Add("刮擦长枪")
        cmbbox.Items.Add("刮擦长枪")
        cmbbox.Items.Add("刮擦长枪")
        cmbbox.Items.Add("刮擦长枪")
        cmbbox.Items.Add("刮擦长枪")
        cmbbox.Items.Add("幽灵长枪（占位）")
        cmbbox.Items.Add("战镰")
        cmbbox.Items.Add("战镰+1")
        cmbbox.Items.Add("战镰+2")
        cmbbox.Items.Add("战镰+3")
        cmbbox.Items.Add("战镰+4")
        cmbbox.Items.Add("战镰+5")
        cmbbox.Items.Add("战镰+6")
        cmbbox.Items.Add("战镰+7")
        cmbbox.Items.Add("战镰+8")
        cmbbox.Items.Add("战镰+9")
        cmbbox.Items.Add("战镰+10")
        cmbbox.Items.Add("锋利战镰+1")
        cmbbox.Items.Add("锋利战镰+2")
        cmbbox.Items.Add("锋利战镰+3")
        cmbbox.Items.Add("锋利战镰+4")
        cmbbox.Items.Add("锋利战镰+5")
        cmbbox.Items.Add("撕裂战镰+1")
        cmbbox.Items.Add("撕裂战镰+2")
        cmbbox.Items.Add("撕裂战镰+3")
        cmbbox.Items.Add("撕裂战镰+4")
        cmbbox.Items.Add("撕裂战镰+5")
        cmbbox.Items.Add("弦月战镰+1")
        cmbbox.Items.Add("弦月战镰+2")
        cmbbox.Items.Add("弦月战镰+3")
        cmbbox.Items.Add("弦月战镰+4")
        cmbbox.Items.Add("弦月战镰+5")
        cmbbox.Items.Add("优质战镰+1")
        cmbbox.Items.Add("优质战镰+2")
        cmbbox.Items.Add("优质战镰+3")
        cmbbox.Items.Add("优质战镰+4")
        cmbbox.Items.Add("优质战镰+5")
        cmbbox.Items.Add("水银战镰+1")
        cmbbox.Items.Add("水银战镰+2")
        cmbbox.Items.Add("水银战镰+3")
        cmbbox.Items.Add("水银战镰+4")
        cmbbox.Items.Add("水银战镰+5")
        cmbbox.Items.Add("月光战镰+1")
        cmbbox.Items.Add("月光战镰+2")
        cmbbox.Items.Add("月光战镰+3")
        cmbbox.Items.Add("月光战镰+4")
        cmbbox.Items.Add("月光战镰+5")
        cmbbox.Items.Add("米尔丹战锤")
        cmbbox.Items.Add("米尔丹战锤+1")
        cmbbox.Items.Add("米尔丹战锤+2")
        cmbbox.Items.Add("米尔丹战锤+3")
        cmbbox.Items.Add("米尔丹战锤+4")
        cmbbox.Items.Add("米尔丹战锤+5")
        cmbbox.Items.Add("米尔丹战锤+6")
        cmbbox.Items.Add("米尔丹战锤+7")
        cmbbox.Items.Add("米尔丹战锤+8")
        cmbbox.Items.Add("米尔丹战锤+9")
        cmbbox.Items.Add("米尔丹战锤+10")
        cmbbox.Items.Add("优质米尔丹战锤+1")
        cmbbox.Items.Add("优质米尔丹战锤+2")
        cmbbox.Items.Add("优质米尔丹战锤+3")
        cmbbox.Items.Add("优质米尔丹战锤+4")
        cmbbox.Items.Add("优质米尔丹战锤+5")
        cmbbox.Items.Add("水银米尔丹战锤+1")
        cmbbox.Items.Add("水银米尔丹战锤+2")
        cmbbox.Items.Add("水银米尔丹战锤+3")
        cmbbox.Items.Add("粉碎米尔丹战锤+1")
        cmbbox.Items.Add("粉碎米尔丹战锤+2")
        cmbbox.Items.Add("粉碎米尔丹战锤+3")
        cmbbox.Items.Add("粉碎米尔丹战锤+4")
        cmbbox.Items.Add("粉碎米尔丹战锤+5")
        cmbbox.Items.Add("龙米尔丹战锤+1")
        cmbbox.Items.Add("龙米尔丹战锤+2")
        cmbbox.Items.Add("龙米尔丹战锤+3")
        cmbbox.Items.Add("龙米尔丹战锤+4")
        cmbbox.Items.Add("龙米尔丹战锤+5")
        cmbbox.Items.Add("月光米尔丹战锤+1")
        cmbbox.Items.Add("月光米尔丹战锤+2")
        cmbbox.Items.Add("月光米尔丹战锤+3")
        cmbbox.Items.Add("月光米尔丹战锤+4")
        cmbbox.Items.Add("月光米尔丹战锤+5")
        cmbbox.Items.Add("神圣米尔丹战锤+1")
        cmbbox.Items.Add("神圣米尔丹战锤+2")
        cmbbox.Items.Add("神圣米尔丹战锤+3")
        cmbbox.Items.Add("神圣米尔丹战锤+4")
        cmbbox.Items.Add("神圣米尔丹战锤+5")
        cmbbox.Items.Add("长柄刀")
        cmbbox.Items.Add("长柄刀+1")
        cmbbox.Items.Add("长柄刀+2")
        cmbbox.Items.Add("长柄刀+3")
        cmbbox.Items.Add("长柄刀+4")
        cmbbox.Items.Add("长柄刀+5")
        cmbbox.Items.Add("长柄刀+6")
        cmbbox.Items.Add("长柄刀+7")
        cmbbox.Items.Add("长柄刀+8")
        cmbbox.Items.Add("长柄刀+9")
        cmbbox.Items.Add("长柄刀+10")
        cmbbox.Items.Add("优质长柄刀+1")
        cmbbox.Items.Add("优质长柄刀+2")
        cmbbox.Items.Add("优质长柄刀+3")
        cmbbox.Items.Add("优质长柄刀+4")
        cmbbox.Items.Add("优质长柄刀+5")
        cmbbox.Items.Add("水银长柄刀+1")
        cmbbox.Items.Add("水银长柄刀+2")
        cmbbox.Items.Add("水银长柄刀+3")
        cmbbox.Items.Add("粉碎长柄刀+1")
        cmbbox.Items.Add("粉碎长柄刀+2")
        cmbbox.Items.Add("粉碎长柄刀+3")
        cmbbox.Items.Add("粉碎长柄刀+4")
        cmbbox.Items.Add("粉碎长柄刀+5")
        cmbbox.Items.Add("龙长柄刀+1")
        cmbbox.Items.Add("龙长柄刀+2")
        cmbbox.Items.Add("龙长柄刀+3")
        cmbbox.Items.Add("龙长柄刀+4")
        cmbbox.Items.Add("龙长柄刀+5")
        cmbbox.Items.Add("月光长柄刀+1")
        cmbbox.Items.Add("月光长柄刀+2")
        cmbbox.Items.Add("月光长柄刀+3")
        cmbbox.Items.Add("月光长柄刀+4")
        cmbbox.Items.Add("月光长柄刀+5")
        cmbbox.Items.Add("神圣长柄刀+1")
        cmbbox.Items.Add("神圣长柄刀+2")
        cmbbox.Items.Add("神圣长柄刀+3")
        cmbbox.Items.Add("神圣长柄刀+4")
        cmbbox.Items.Add("神圣长柄刀+5")
        cmbbox.Items.Add("磷光长矛")
        cmbbox.Items.Add("磷光长矛+1")
        cmbbox.Items.Add("磷光长矛+2")
        cmbbox.Items.Add("磷光长矛+3")
        cmbbox.Items.Add("磷光长矛+4")
        cmbbox.Items.Add("磷光长矛+5")
        cmbbox.Items.Add("幽灵长枪 #2（占位）")
        cmbbox.Items.Add("木质魔法触媒")
        cmbbox.Items.Add("粉碎木质魔法触媒+1")
        cmbbox.Items.Add("粉碎木质魔法触媒+2")
        cmbbox.Items.Add("粉碎木质魔法触媒+3")
        cmbbox.Items.Add("粉碎木质魔法触媒+4")
        cmbbox.Items.Add("粉碎木质魔法触媒+5")
        cmbbox.Items.Add("银制魔法触媒")
        cmbbox.Items.Add("粉碎银制魔法触媒+1")
        cmbbox.Items.Add("粉碎银制魔法触媒+2")
        cmbbox.Items.Add("粉碎银制魔法触媒+3")
        cmbbox.Items.Add("粉碎银制魔法触媒+4")
        cmbbox.Items.Add("粉碎银制魔法触媒+5")
        cmbbox.Items.Add("疯狂触媒")
        cmbbox.Items.Add("疯狂触媒")
        cmbbox.Items.Add("神祇符咒")
        cmbbox.Items.Add("野兽符咒")
        cmbbox.Items.Add("幽灵触媒（占位）")
        cmbbox.Items.Add("铁指虎")
        cmbbox.Items.Add("粉碎铁指虎+1")
        cmbbox.Items.Add("粉碎铁指虎+2")
        cmbbox.Items.Add("粉碎铁指虎+3")
        cmbbox.Items.Add("粉碎铁指虎+4")
        cmbbox.Items.Add("粉碎铁指虎+5")
        cmbbox.Items.Add("神圣铁指虎+1")
        cmbbox.Items.Add("神圣铁指虎+2")
        cmbbox.Items.Add("神圣铁指虎+3")
        cmbbox.Items.Add("神圣铁指虎+4")
        cmbbox.Items.Add("神圣铁指虎+5")
        cmbbox.Items.Add("铁指虎+1")
        cmbbox.Items.Add("铁指虎+2")
        cmbbox.Items.Add("铁指虎+3")
        cmbbox.Items.Add("铁指虎+4")
        cmbbox.Items.Add("铁指虎+5")
        cmbbox.Items.Add("铁指虎+6")
        cmbbox.Items.Add("铁指虎+7")
        cmbbox.Items.Add("铁指虎+8")
        cmbbox.Items.Add("铁指虎+9")
        cmbbox.Items.Add("铁指虎+10")
        cmbbox.Items.Add("优质铁指虎+1")
        cmbbox.Items.Add("优质铁指虎+2")
        cmbbox.Items.Add("优质铁指虎+3")
        cmbbox.Items.Add("优质铁指虎+4")
        cmbbox.Items.Add("优质铁指虎+5")
        cmbbox.Items.Add("龙铁指虎+1")
        cmbbox.Items.Add("龙铁指虎+2")
        cmbbox.Items.Add("龙铁指虎+3")
        cmbbox.Items.Add("龙铁指虎+4")
        cmbbox.Items.Add("龙铁指虎+5")
        cmbbox.Items.Add("月光铁指虎+1")
        cmbbox.Items.Add("月光铁指虎+2")
        cmbbox.Items.Add("月光铁指虎+3")
        cmbbox.Items.Add("月光铁指虎+4")
        cmbbox.Items.Add("月光铁指虎+5")
        cmbbox.Items.Add("利爪")
        cmbbox.Items.Add("利爪+1")
        cmbbox.Items.Add("利爪+2")
        cmbbox.Items.Add("利爪+3")
        cmbbox.Items.Add("利爪+4")
        cmbbox.Items.Add("利爪+5")
        cmbbox.Items.Add("利爪+6")
        cmbbox.Items.Add("利爪+7")
        cmbbox.Items.Add("利爪+8")
        cmbbox.Items.Add("利爪+9")
        cmbbox.Items.Add("利爪+10")
        cmbbox.Items.Add("锋利利爪+1")
        cmbbox.Items.Add("锋利利爪+2")
        cmbbox.Items.Add("锋利利爪+3")
        cmbbox.Items.Add("锋利利爪+4")
        cmbbox.Items.Add("锋利利爪+5")
        cmbbox.Items.Add("撕裂利爪+1")
        cmbbox.Items.Add("撕裂利爪+2")
        cmbbox.Items.Add("撕裂利爪+3")
        cmbbox.Items.Add("撕裂利爪+4")
        cmbbox.Items.Add("撕裂利爪+5")
        cmbbox.Items.Add("弦月利爪+1")
        cmbbox.Items.Add("弦月利爪+2")
        cmbbox.Items.Add("弦月利爪+3")
        cmbbox.Items.Add("弦月利爪+4")
        cmbbox.Items.Add("弦月利爪+5")
        cmbbox.Items.Add("优质利爪+1")
        cmbbox.Items.Add("优质利爪+2")
        cmbbox.Items.Add("优质利爪+3")
        cmbbox.Items.Add("优质利爪+4")
        cmbbox.Items.Add("优质利爪+5")
        cmbbox.Items.Add("水银利爪+1")
        cmbbox.Items.Add("水银利爪+2")
        cmbbox.Items.Add("水银利爪+3")
        cmbbox.Items.Add("水银利爪+4")
        cmbbox.Items.Add("水银利爪+5")
        cmbbox.Items.Add("月光利爪+1")
        cmbbox.Items.Add("月光利爪+2")
        cmbbox.Items.Add("月光利爪+3")
        cmbbox.Items.Add("月光利爪+4")
        cmbbox.Items.Add("月光利爪+5")
        cmbbox.Items.Add("神之手")
        cmbbox.Items.Add("神之手+1")
        cmbbox.Items.Add("神之手+2")
        cmbbox.Items.Add("神之手+3")
        cmbbox.Items.Add("神之手+4")
        cmbbox.Items.Add("神之手+5")
        cmbbox.Items.Add("赤手空拳")
        cmbbox.Items.Add("幽灵拳套（占位）")
        cmbbox.Items.Add("短弓")
        cmbbox.Items.Add("短弓+1")
        cmbbox.Items.Add("短弓+2")
        cmbbox.Items.Add("短弓+3")
        cmbbox.Items.Add("短弓+4")
        cmbbox.Items.Add("短弓+5")
        cmbbox.Items.Add("短弓+6")
        cmbbox.Items.Add("短弓+7")
        cmbbox.Items.Add("短弓+8")
        cmbbox.Items.Add("短弓+9")
        cmbbox.Items.Add("短弓+10")
        cmbbox.Items.Add("短弓（乱码条目）+1")
        cmbbox.Items.Add("短弓（乱码条目）+2")
        cmbbox.Items.Add("短弓（乱码条目）+3")
        cmbbox.Items.Add("短弓（乱码条目）+4")
        cmbbox.Items.Add("短弓（乱码条目）+5")
        cmbbox.Items.Add("黏性短弓+1")
        cmbbox.Items.Add("黏性短弓+2")
        cmbbox.Items.Add("黏性短弓+3")
        cmbbox.Items.Add("黏性短弓+4")
        cmbbox.Items.Add("黏性短弓+5")
        cmbbox.Items.Add("优质短弓+1")
        cmbbox.Items.Add("优质短弓+2")
        cmbbox.Items.Add("优质短弓+3")
        cmbbox.Items.Add("优质短弓+4")
        cmbbox.Items.Add("优质短弓+5")
        cmbbox.Items.Add("复合短弓")
        cmbbox.Items.Add("复合短弓+1")
        cmbbox.Items.Add("复合短弓+2")
        cmbbox.Items.Add("复合短弓+3")
        cmbbox.Items.Add("复合短弓+4")
        cmbbox.Items.Add("复合短弓+5")
        cmbbox.Items.Add("复合短弓+6")
        cmbbox.Items.Add("复合短弓+7")
        cmbbox.Items.Add("复合短弓+8")
        cmbbox.Items.Add("复合短弓+9")
        cmbbox.Items.Add("复合短弓+10")
        cmbbox.Items.Add("复合短弓（乱码条目）+1")
        cmbbox.Items.Add("复合短弓（乱码条目）+2")
        cmbbox.Items.Add("复合短弓（乱码条目）+3")
        cmbbox.Items.Add("复合短弓（乱码条目）+4")
        cmbbox.Items.Add("复合短弓（乱码条目）+5")
        cmbbox.Items.Add("黏性复合短弓+1")
        cmbbox.Items.Add("黏性复合短弓+2")
        cmbbox.Items.Add("黏性复合短弓+3")
        cmbbox.Items.Add("黏性复合短弓+4")
        cmbbox.Items.Add("黏性复合短弓+5")
        cmbbox.Items.Add("优质复合短弓+1")
        cmbbox.Items.Add("优质复合短弓+2")
        cmbbox.Items.Add("优质复合短弓+3")
        cmbbox.Items.Add("优质复合短弓+4")
        cmbbox.Items.Add("优质复合短弓+5")
        cmbbox.Items.Add("长弓")
        cmbbox.Items.Add("长弓+1")
        cmbbox.Items.Add("长弓+2")
        cmbbox.Items.Add("长弓+3")
        cmbbox.Items.Add("长弓+4")
        cmbbox.Items.Add("长弓+5")
        cmbbox.Items.Add("长弓+6")
        cmbbox.Items.Add("长弓+7")
        cmbbox.Items.Add("长弓+8")
        cmbbox.Items.Add("长弓+9")
        cmbbox.Items.Add("长弓+10")
        cmbbox.Items.Add("长弓（乱码条目）+1")
        cmbbox.Items.Add("长弓（乱码条目）+2")
        cmbbox.Items.Add("长弓（乱码条目）+3")
        cmbbox.Items.Add("长弓（乱码条目）+4")
        cmbbox.Items.Add("长弓（乱码条目）+5")
        cmbbox.Items.Add("黏性长弓+1")
        cmbbox.Items.Add("黏性长弓+2")
        cmbbox.Items.Add("黏性长弓+3")
        cmbbox.Items.Add("黏性长弓+4")
        cmbbox.Items.Add("黏性长弓+5")
        cmbbox.Items.Add("优质长弓+1")
        cmbbox.Items.Add("优质长弓+2")
        cmbbox.Items.Add("优质长弓+3")
        cmbbox.Items.Add("优质长弓+4")
        cmbbox.Items.Add("优质长弓+5")
        cmbbox.Items.Add("复合长弓")
        cmbbox.Items.Add("复合长弓+1")
        cmbbox.Items.Add("复合长弓+2")
        cmbbox.Items.Add("复合长弓+3")
        cmbbox.Items.Add("复合长弓+4")
        cmbbox.Items.Add("复合长弓+5")
        cmbbox.Items.Add("复合长弓+6")
        cmbbox.Items.Add("复合长弓+7")
        cmbbox.Items.Add("复合长弓+8")
        cmbbox.Items.Add("复合长弓+9")
        cmbbox.Items.Add("复合长弓+10")
        cmbbox.Items.Add("复合长弓（乱码条目）+1")
        cmbbox.Items.Add("复合长弓（乱码条目）+2")
        cmbbox.Items.Add("复合长弓（乱码条目）+3")
        cmbbox.Items.Add("复合长弓（乱码条目）+4")
        cmbbox.Items.Add("复合长弓（乱码条目）+5")
        cmbbox.Items.Add("黏性复合长弓+1")
        cmbbox.Items.Add("黏性复合长弓+2")
        cmbbox.Items.Add("黏性复合长弓+3")
        cmbbox.Items.Add("黏性复合长弓+4")
        cmbbox.Items.Add("黏性复合长弓+5")
        cmbbox.Items.Add("优质复合长弓+1")
        cmbbox.Items.Add("优质复合长弓+2")
        cmbbox.Items.Add("优质复合长弓+3")
        cmbbox.Items.Add("优质复合长弓+4")
        cmbbox.Items.Add("优质复合长弓+5")
        cmbbox.Items.Add("白木弓")
        cmbbox.Items.Add("白木弓+1")
        cmbbox.Items.Add("白木弓+2")
        cmbbox.Items.Add("白木弓+3")
        cmbbox.Items.Add("白木弓+4")
        cmbbox.Items.Add("白木弓+5")
        cmbbox.Items.Add("熔岩弓")
        cmbbox.Items.Add("熔岩弓")
        cmbbox.Items.Add("熔岩弓")
        cmbbox.Items.Add("熔岩弓")
        cmbbox.Items.Add("幽灵短弓（占位）")
        cmbbox.Items.Add("轻十字弩")
        cmbbox.Items.Add("重十字弩")
        cmbbox.Items.Add("石像鬼十字弩")
        cmbbox.Items.Add("幽灵十字弩（占位）")
        cmbbox.Items.Add("小圆盾")
        cmbbox.Items.Add("小圆盾+1")
        cmbbox.Items.Add("小圆盾+2")
        cmbbox.Items.Add("小圆盾+3")
        cmbbox.Items.Add("小圆盾+4")
        cmbbox.Items.Add("小圆盾+5")
        cmbbox.Items.Add("小圆盾+6")
        cmbbox.Items.Add("小圆盾+7")
        cmbbox.Items.Add("小圆盾+8")
        cmbbox.Items.Add("小圆盾+9")
        cmbbox.Items.Add("小圆盾+10")
        cmbbox.Items.Add("小圆盾（乱码条目）+1")
        cmbbox.Items.Add("小圆盾（乱码条目）+2")
        cmbbox.Items.Add("小圆盾（乱码条目）+3")
        cmbbox.Items.Add("小圆盾（乱码条目）+4")
        cmbbox.Items.Add("小圆盾（乱码条目）+5")
        cmbbox.Items.Add("黑暗小圆盾+1")
        cmbbox.Items.Add("黑暗小圆盾+2")
        cmbbox.Items.Add("黑暗小圆盾+3")
        cmbbox.Items.Add("黑暗小圆盾+4")
        cmbbox.Items.Add("黑暗小圆盾+5")
        cmbbox.Items.Add("木盾")
        cmbbox.Items.Add("鹤形盾")
        cmbbox.Items.Add("鹤形盾+1")
        cmbbox.Items.Add("鹤形盾+2")
        cmbbox.Items.Add("鹤形盾+3")
        cmbbox.Items.Add("鹤形盾+4")
        cmbbox.Items.Add("鹤形盾+5")
        cmbbox.Items.Add("鹤形盾+6")
        cmbbox.Items.Add("鹤形盾+7")
        cmbbox.Items.Add("鹤形盾+8")
        cmbbox.Items.Add("鹤形盾+9")
        cmbbox.Items.Add("鹤形盾+10")
        cmbbox.Items.Add("鹤形盾（乱码条目）+1")
        cmbbox.Items.Add("鹤形盾（乱码条目）+2")
        cmbbox.Items.Add("鹤形盾（乱码条目）+3")
        cmbbox.Items.Add("鹤形盾（乱码条目）+4")
        cmbbox.Items.Add("鹤形盾（乱码条目）+5")
        cmbbox.Items.Add("黑暗鹤形盾+1")
        cmbbox.Items.Add("黑暗鹤形盾+2")
        cmbbox.Items.Add("黑暗鹤形盾+3")
        cmbbox.Items.Add("黑暗鹤形盾+4")
        cmbbox.Items.Add("黑暗鹤形盾+5")
        cmbbox.Items.Add("鸢形盾")
        cmbbox.Items.Add("鸢形盾+1")
        cmbbox.Items.Add("鸢形盾+2")
        cmbbox.Items.Add("鸢形盾+3")
        cmbbox.Items.Add("鸢形盾+4")
        cmbbox.Items.Add("鸢形盾+5")
        cmbbox.Items.Add("鸢形盾+6")
        cmbbox.Items.Add("鸢形盾+7")
        cmbbox.Items.Add("鸢形盾+8")
        cmbbox.Items.Add("鸢形盾+9")
        cmbbox.Items.Add("鸢形盾+10")
        cmbbox.Items.Add("鸢形盾（乱码条目）+1")
        cmbbox.Items.Add("鸢形盾（乱码条目）+2")
        cmbbox.Items.Add("鸢形盾（乱码条目）+3")
        cmbbox.Items.Add("鸢形盾（乱码条目）+4")
        cmbbox.Items.Add("鸢形盾（乱码条目）+5")
        cmbbox.Items.Add("黑暗鸢形盾+1")
        cmbbox.Items.Add("黑暗鸢形盾+2")
        cmbbox.Items.Add("黑暗鸢形盾+3")
        cmbbox.Items.Add("黑暗鸢形盾+4")
        cmbbox.Items.Add("黑暗鸢形盾+5")
        cmbbox.Items.Add("审判者之盾")
        cmbbox.Items.Add("审判者之盾+1")
        cmbbox.Items.Add("审判者之盾+2")
        cmbbox.Items.Add("审判者之盾+3")
        cmbbox.Items.Add("审判者之盾+4")
        cmbbox.Items.Add("审判者之盾+5")
        cmbbox.Items.Add("审判者之盾（乱码条目）+1")
        cmbbox.Items.Add("审判者之盾（乱码条目）+2")
        cmbbox.Items.Add("审判者之盾（乱码条目）+3")
        cmbbox.Items.Add("审判者之盾（乱码条目）+4")
        cmbbox.Items.Add("审判者之盾（乱码条目）+5")
        cmbbox.Items.Add("尖刺盾")
        cmbbox.Items.Add("尖刺盾+1")
        cmbbox.Items.Add("尖刺盾+2")
        cmbbox.Items.Add("尖刺盾+3")
        cmbbox.Items.Add("尖刺盾+4")
        cmbbox.Items.Add("尖刺盾+5")
        cmbbox.Items.Add("尖刺盾+6")
        cmbbox.Items.Add("尖刺盾+7")
        cmbbox.Items.Add("尖刺盾+8")
        cmbbox.Items.Add("尖刺盾+9")
        cmbbox.Items.Add("尖刺盾+10")
        cmbbox.Items.Add("尖刺盾（乱码条目）+1")
        cmbbox.Items.Add("尖刺盾（乱码条目）+2")
        cmbbox.Items.Add("尖刺盾（乱码条目）+3")
        cmbbox.Items.Add("尖刺盾（乱码条目）+4")
        cmbbox.Items.Add("尖刺盾（乱码条目）+5")
        cmbbox.Items.Add("锋利尖刺盾+1")
        cmbbox.Items.Add("锋利尖刺盾+2")
        cmbbox.Items.Add("锋利尖刺盾+3")
        cmbbox.Items.Add("锋利尖刺盾+4")
        cmbbox.Items.Add("锋利尖刺盾+5")
        cmbbox.Items.Add("塔盾")
        cmbbox.Items.Add("塔盾+1")
        cmbbox.Items.Add("塔盾+2")
        cmbbox.Items.Add("塔盾+3")
        cmbbox.Items.Add("塔盾+4")
        cmbbox.Items.Add("塔盾+5")
        cmbbox.Items.Add("黑暗银质盾牌")
        cmbbox.Items.Add("黑暗银质盾牌+1")
        cmbbox.Items.Add("黑暗银质盾牌+2")
        cmbbox.Items.Add("黑暗银质盾牌+3")
        cmbbox.Items.Add("黑暗银质盾牌+4")
        cmbbox.Items.Add("黑暗银质盾牌+5")
        cmbbox.Items.Add("士兵盾")
        cmbbox.Items.Add("士兵盾+1")
        cmbbox.Items.Add("士兵盾+2")
        cmbbox.Items.Add("士兵盾+3")
        cmbbox.Items.Add("士兵盾+4")
        cmbbox.Items.Add("士兵盾+5")
        cmbbox.Items.Add("士兵盾+6")
        cmbbox.Items.Add("士兵盾+7")
        cmbbox.Items.Add("士兵盾+8")
        cmbbox.Items.Add("士兵盾+9")
        cmbbox.Items.Add("士兵盾+10")
        cmbbox.Items.Add("黑暗士兵盾+1")
        cmbbox.Items.Add("黑暗士兵盾+2")
        cmbbox.Items.Add("黑暗士兵盾+3")
        cmbbox.Items.Add("黑暗士兵盾+4")
        cmbbox.Items.Add("黑暗士兵盾+5")
        cmbbox.Items.Add("骑士盾")
        cmbbox.Items.Add("骑士盾+1")
        cmbbox.Items.Add("骑士盾+2")
        cmbbox.Items.Add("骑士盾+3")
        cmbbox.Items.Add("骑士盾+4")
        cmbbox.Items.Add("骑士盾+5")
        cmbbox.Items.Add("骑士盾+6")
        cmbbox.Items.Add("骑士盾+7")
        cmbbox.Items.Add("骑士盾+8")
        cmbbox.Items.Add("骑士盾+9")
        cmbbox.Items.Add("骑士盾+10")
        cmbbox.Items.Add("骑士盾（乱码条目）+1")
        cmbbox.Items.Add("骑士盾（乱码条目）+2")
        cmbbox.Items.Add("骑士盾（乱码条目）+3")
        cmbbox.Items.Add("骑士盾（乱码条目）+4")
        cmbbox.Items.Add("骑士盾（乱码条目）+5")
        cmbbox.Items.Add("黑暗骑士盾+1")
        cmbbox.Items.Add("黑暗骑士盾+2")
        cmbbox.Items.Add("黑暗骑士盾+3")
        cmbbox.Items.Add("黑暗骑士盾+4")
        cmbbox.Items.Add("黑暗骑士盾+5")
        cmbbox.Items.Add("奴隶盾")
        cmbbox.Items.Add("符文之盾")
        cmbbox.Items.Add("符文之盾+1")
        cmbbox.Items.Add("符文之盾+2")
        cmbbox.Items.Add("符文之盾+3")
        cmbbox.Items.Add("符文之盾+4")
        cmbbox.Items.Add("符文之盾+5")
        cmbbox.Items.Add("大型柴木盾")
        cmbbox.Items.Add("大型柴木盾+1")
        cmbbox.Items.Add("大型柴木盾+2")
        cmbbox.Items.Add("大型柴木盾+3")
        cmbbox.Items.Add("大型柴木盾+4")
        cmbbox.Items.Add("大型柴木盾+5")
        cmbbox.Items.Add("钢制盾")
        cmbbox.Items.Add("钢制盾+1")
        cmbbox.Items.Add("钢制盾+2")
        cmbbox.Items.Add("钢制盾+3")
        cmbbox.Items.Add("钢制盾+4")
        cmbbox.Items.Add("钢制盾+5")
        cmbbox.Items.Add("钢制盾+6")
        cmbbox.Items.Add("钢制盾+7")
        cmbbox.Items.Add("钢制盾+8")
        cmbbox.Items.Add("钢制盾+9")
        cmbbox.Items.Add("钢制盾+10")
        cmbbox.Items.Add("黑暗钢制盾+1")
        cmbbox.Items.Add("黑暗钢制盾+2")
        cmbbox.Items.Add("黑暗钢制盾+3")
        cmbbox.Items.Add("黑暗钢制盾+4")
        cmbbox.Items.Add("黑暗钢制盾+5")
        cmbbox.Items.Add("紫焰盾")
        cmbbox.Items.Add("紫焰盾+1")
        cmbbox.Items.Add("紫焰盾+2")
        cmbbox.Items.Add("紫焰盾+3")
        cmbbox.Items.Add("紫焰盾+4")
        cmbbox.Items.Add("紫焰盾+5")
        cmbbox.Items.Add("紫焰盾+6")
        cmbbox.Items.Add("紫焰盾+7")
        cmbbox.Items.Add("紫焰盾+8")
        cmbbox.Items.Add("紫焰盾+9")
        cmbbox.Items.Add("紫焰盾+10")
        cmbbox.Items.Add("黑暗紫焰盾+1")
        cmbbox.Items.Add("黑暗紫焰盾+2")
        cmbbox.Items.Add("黑暗紫焰盾+3")
        cmbbox.Items.Add("黑暗紫焰盾+4")
        cmbbox.Items.Add("黑暗紫焰盾+5")
        cmbbox.Items.Add("皮革盾")
        cmbbox.Items.Add("幽灵盾牌（占位）")
        cmbbox.Items.Add("箭矢")
        cmbbox.Items.Add("重箭")
        cmbbox.Items.Add("轻箭")
        cmbbox.Items.Add("无内容载入（乱码条目）")
        cmbbox.Items.Add("火箭")
        cmbbox.Items.Add("腐箭")
        cmbbox.Items.Add("圣光箭")
        cmbbox.Items.Add("白箭")
        cmbbox.Items.Add("木箭")
        cmbbox.Items.Add("幽灵箭袋（占位）")
        cmbbox.Items.Add("弩矢")
        cmbbox.Items.Add("重弩矢")
        cmbbox.Items.Add("黑色魔箭")
        cmbbox.Items.Add("木弩矢")
        cmbbox.Items.Add("---无武器---")
    End Sub
    Sub InitSpells(cmbbox As ComboBox)
        cmbbox.Items.Clear()
        cmbbox.Items.Add("测试")
        cmbbox.Items.Add("测试火球")
        cmbbox.Items.Add("测试武器附魔")
        cmbbox.Items.Add("测试治愈")
        cmbbox.Items.Add("测试求救印记")
        cmbbox.Items.Add("召唤魔法方块")
        cmbbox.Items.Add("灵魂箭")
        cmbbox.Items.Add("掷火")
        cmbbox.Items.Add("舒缓")
        cmbbox.Items.Add("武器附魔")
        cmbbox.Items.Add("武器诅咒")
        cmbbox.Items.Add("灵魂饥渴")
        cmbbox.Items.Add("毒云")
        cmbbox.Items.Add("恶魔恶戏")
        cmbbox.Items.Add("火球术")
        cmbbox.Items.Add("点燃")
        cmbbox.Items.Add("灵魂光弹")
        cmbbox.Items.Add("追踪灵魂箭")
        cmbbox.Items.Add("斗篷")
        cmbbox.Items.Add("防护")
        cmbbox.Items.Add("轻型武器")
        cmbbox.Items.Add("水幕")
        cmbbox.Items.Add("死亡云")
        cmbbox.Items.Add("火焰喷射")
        cmbbox.Items.Add("吸魂")
        cmbbox.Items.Add("酸云")
        cmbbox.Items.Add("守护")
        cmbbox.Items.Add("火焰风暴")
        cmbbox.Items.Add("神之愤怒")
        cmbbox.Items.Add("反魔法结界")
        cmbbox.Items.Add("恢复")
        cmbbox.Items.Add("二度机会")
        cmbbox.Items.Add("再生")
        cmbbox.Items.Add("复活术")
        cmbbox.Items.Add("治愈术")
        cmbbox.Items.Add("隐匿灵魂")
        cmbbox.Items.Add("撤离")
        cmbbox.Items.Add("放逐")
        cmbbox.Items.Add("治疗术")
        cmbbox.Items.Add("解毒药")
    End Sub

    Sub dgvBuild(ByRef dgv As DataGridView, cmb As ComboBox, name As String)

        Dim dgvcmb As New DataGridViewComboBoxColumn

        dgvcmb.HeaderText = name
        dgvcmb.Name = name

        For i = 0 To cmb.Items.Count - 1
            dgvcmb.Items.Add(cmb.Items(i))
        Next

        dgv.Columns.Add(dgvcmb)

        dgv.Columns(0).Width = 250
        dgv.Columns.Add("Count", "数量")
        dgv.Columns(1).Width = 50
        dgv.Columns.Add("Idx1", "索引1") 'Array Index
        dgv.Columns(2).Width = 50
        dgv.Columns.Add("Misc1", "属性1")
        dgv.Columns(3).Width = 50
        dgv.Columns.Add("Idx2", "索引2") 'Display Index
        dgv.Columns(4).Width = 50
        dgv.Columns.Add("Misc2", "属性2")
        dgv.Columns(5).Width = 50
        dgv.Columns.Add("耐久", "耐久")
        dgv.Columns(6).Width = 100
    End Sub
    Sub dgvSpellBuild(ByRef dgv As DataGridView, cmb As ComboBox, name As String)

        Dim dgvcmb As New DataGridViewComboBoxColumn
        Dim dgvcmb2 As New DataGridViewComboBoxColumn

        dgvcmb.HeaderText = name
        dgvcmb.Name = name

        dgvcmb2.HeaderText = "状态"
        dgvcmb2.Name = "Status"

        dgvcmb2.Items.Add("无法使用")
        dgvcmb2.Items.Add("未知")
        dgvcmb2.Items.Add("已发现")
        dgvcmb2.Items.Add("已记忆")

        For i = 0 To cmb.Items.Count - 1
            dgvcmb.Items.Add(cmb.Items(i))
        Next

        dgv.Columns.Add(dgvcmb)
        dgv.Columns(0).Width = 250
        dgv.Columns.Add(dgvcmb2)
        dgv.Columns(1).Width = 150
        dgv.Columns.Add("Misc1", "属性1")
        dgv.Columns(2).Width = 100
        dgv.Columns.Add("Misc2", "属性2")
        dgv.Columns(3).Width = 100
    End Sub

    Private Sub DeS_Load(sender As Object, e As EventArgs) Handles MyBase.Load


        InitArrays()

        InitWeaps(cmbLeftHand1)
        InitWeaps(cmbLeftHand2)
        InitWeaps(cmbRightHand1)
        InitWeaps(cmbRightHand2)
        InitWeaps(cmbArrows)
        InitWeaps(cmbBolts)
        InitSpells(cmbSpellSlot1)

        cllSpellStatus = {"无法使用", "未知", "已发现", "已记忆"}


        dgvBuild(dgvWeapons, cmbLeftHand1, "武器")
        dgvBuild(dgvArmor, cmbChest, "防具")
        dgvBuild(dgvRings, cmbRing1, "戒指")
        dgvBuild(dgvGoods, cmbQuickSlot1, "杂物")
        dgvSpellBuild(dgvSpells, cmbSpellSlot1, "魔法/奇迹")

        UiTheme.Apply(Me)

    End Sub

    Private Sub dgv_DefaultValuesNeeded(ByVal sender As Object, ByVal e As System.Windows.Forms.DataGridViewRowEventArgs) _
    Handles dgvWeapons.DefaultValuesNeeded, dgvArmor.DefaultValuesNeeded, dgvRings.DefaultValuesNeeded,
    dgvGoods.DefaultValuesNeeded


        With e.Row
            .Cells("Count").Value = 1
            .Cells("Misc1").Value = 0
            .Cells("Idx1").Value = 999    'Array Index
            .Cells("Misc2").Value = &H1000000
            .Cells("Idx2").Value = 999    'Display Index
            .Cells("耐久").Value = 999
        End With

    End Sub
    Private Sub dgvSpells_DefaultValuesNeeded(ByVal sender As Object, ByVal e As System.Windows.Forms.DataGridViewRowEventArgs) _
Handles dgvSpells.DefaultValuesNeeded
        With e.Row
            .Cells("Status").Value = "无法使用"
            .Cells("Misc1").Value = 0
            .Cells("Misc2").Value = 0
        End With

    End Sub


    Private Sub txt_Drop(sender As Object, e As System.Windows.Forms.DragEventArgs) Handles txtDeSFolder.DragDrop
        Dim file() As String = e.Data.GetData(DataFormats.FileDrop)
        sender.Text = Microsoft.VisualBasic.Left(file(0), InStrRev(file(0), "\"))
    End Sub
    Private Sub txt_DragEnter(sender As Object, e As System.Windows.Forms.DragEventArgs) Handles txtDeSFolder.DragEnter
        e.Effect = DragDropEffects.Copy
    End Sub
End Class

