<?xml version="1.0" encoding="UTF-8"?>
<assembly xmlns="urn:schemas-microsoft-com:asm.v3" manifestVersion="1.0" copyright="Copyright (c) Microsoft Corporation. All Rights Reserved.">
  <assemblyIdentity name="Microsoft-Windows-CPFilters" version="6.1.7601.17528" processorArchitecture="x86" language="neutral" buildType="release" publicKeyToken="31bf3856ad364e35" versionScope="nonSxS" />
  <dependency discoverable="no" resourceType="Resources">
    <dependentAssembly dependencyType="prerequisite">
      <assemblyIdentity name="Microsoft-Windows-CPFilters.Resources" version="6.1.7601.17528" processorArchitecture="x86" language="*" buildType="release" publicKeyToken="31bf3856ad364e35" versionScope="nonSxS" />
    </dependentAssembly>
  </dependency>
  <file name="CPFilters.dll" destinationPath="$(runtime.system32)\" sourceName="CPFilters.dll" sourcePath=".\" importPath="$(build.nttree)\production\warbird\">
    <securityDescriptor name="WRP_FILE_DEFAULT_SDDL" />
    <asmv2:hash xmlns:asmv2="urn:schemas-microsoft-com:asm.v2">
      <dsig:Transforms xmlns:dsig="http://www.w3.org/2000/09/xmldsig#">
        <dsig:Transform Algorithm="urn:schemas-microsoft-com:HashTransforms.Identity" />
      </dsig:Transforms>
      <dsig:DigestMethod xmlns:dsig="http://www.w3.org/2000/09/xmldsig#" Algorithm="http://www.w3.org/2000/09/xmldsig#sha256" />
      <dsig:DigestValue xmlns:dsig="http://www.w3.org/2000/09/xmldsig#">0/jV5g0vksTYGaBCzau3Jz8SFAceSNbVzMwf5zdasVg=</dsig:DigestValue>
    </asmv2:hash>
  </file>
  <registryKeys>
    <registryKey keyName="HKEY_CLASSES_ROOT\CLSID\{09144FD6-BB29-11DB-96F1-005056C00008}\" owner="false">
      <registryValue name="" valueType="REG_SZ" value="PBDA DTFilter" operationHint="replace" owner="true" />
      <securityDescriptor name="WRP_REGKEY_DEFAULT_SDDL" />
    </registryKey>
    <registryKey keyName="HKEY_CLASSES_ROOT\CLSID\{09144FD6-BB29-11DB-96F1-005056C00008}\InprocServer32\" owner="false">
      <registryValue name="" valueType="REG_SZ" value="$(runtime.system32)\CPFilters.dll" operationHint="replace" owner="true" />
      <registryValue name="ThreadingModel" valueType="REG_SZ" value="Both" operationHint="replace" owner="true" />
    </registryKey>
    <registryKey keyName="HKEY_CLASSES_ROOT\CLSID\{76B4FCAC-BB29-11DB-96F1-005056C00008}\" owner="false">
      <registryValue name="" valueType="REG_SZ" value="PBDA ETFilter" operationHint="replace" owner="true" />
      <securityDescriptor name="WRP_REGKEY_DEFAULT_SDDL" />
    </registryKey>
    <registryKey keyName="HKEY_CLASSES_ROOT\CLSID\{76B4FCAC-BB29-11DB-96F1-005056C00008}\InprocServer32\" owner="false">
      <registryValue name="" valueType="REG_SZ" value="$(runtime.system32)\CPFilters.dll" operationHint="replace" owner="true" />
      <registryValue name="ThreadingModel" valueType="REG_SZ" value="Both" operationHint="replace" owner="true" />
    </registryKey>
    <registryKey keyName="HKEY_CLASSES_ROOT\CLSID\{89C2E132-C29B-11DB-96FA-005056C00008}\" owner="false">
      <registryValue name="" valueType="REG_SZ" value="PBDA PTFilter" operationHint="replace" owner="true" />
      <securityDescriptor name="WRP_REGKEY_DEFAULT_SDDL" />
    </registryKey>
    <registryKey keyName="HKEY_CLASSES_ROOT\CLSID\{89C2E132-C29B-11DB-96FA-005056C00008}\InprocServer32\" owner="false">
      <registryValue name="" valueType="REG_SZ" value="$(runtime.system32)\CPFilters.dll" operationHint="replace" owner="true" />
      <registryValue name="ThreadingModel" valueType="REG_SZ" value="Both" operationHint="replace" owner="true" />
    </registryKey>
    <registryKey keyName="HKEY_CLASSES_ROOT\CLSID\{4A56AF32-C21F-11DB-96FA-005056C00008}\Instance\PBDA DTFilter" owner="false">
      <registryValue name="FriendlyName" valueType="REG_SZ" value="PBDA DTFilter" operationHint="replace" owner="true" />
      <registryValue name="CLSID" valueType="REG_SZ" value="{09144FD6-BB29-11DB-96F1-005056C00008}" operationHint="replace" owner="true" />
      <registryValue name="FilterData" valueType="REG_BINARY" value="020000000000600002000000000000003070693300000000000000000400000000000000000000003074793300000000600100007001000031747933000000008001000070010000327479330000000090010000700100003374793300000000A0010000700100003170693308000000000000000E0000000000000000000000307479330000000080010000B0010000317479330000000080010000C0010000327479330000000060010000D0010000337479330000000060010000E0010000347479330000000060010000F001000035747933000000006001000000020000367479330000000060010000100200003774793300000000A0010000200200003874793300000000A0010000300200003974793300000000A0010000400200003A7479330000000050020000600200003B7479330000000050020000700200003C7479330000000050020000800200003D7479330000000050020000900200006175647300001000800000AA00389B7128BDAD46D06F964793B2155C51DC048D7669647300001000800000AA00389B71898A8BB849B0804CADCF5898985E22C16C175F45064BCE479AEF8CAEF73DF7B526806DE046DBCF11B4D100805F6CBBEA4832363400001000800000AA00389B7181EB36E44F52CE119F530020AF0BA7702C806DE046DBCF11B4D100805F6CBBEA2B806DE046DBCF11B4D100805F6CBBEA0016000000001000800000AA00389B710216000000001000800000AA00389B715BE592C82D25B542A316D997E7A5D995B088D91EFC3F23458725347BEEC1A8A079859F4AF86B92438A6DD2DD09FA786120806DE046DBCF11B4D100805F6CBBEAE3762AF70AEBD011ACE40000C0CC16BAC3CBFF34B3D571419002D4C60301697F7DD69D05552E414D8D1B01F5E4F50607286DDC36A6F1164290489CFCEFEB5EBA" operationHint="replace" owner="true" />
    </registryKey>
    <registryKey keyName="HKEY_CLASSES_ROOT\CLSID\{4A56AF32-C21F-11DB-96FA-005056C00008}\Instance\PBDA ETFilter" owner="false">
      <registryValue name="FriendlyName" valueType="REG_SZ" value="PBDA ETFilter" operationHint="replace" owner="true" />
      <registryValue name="CLSID" valueType="REG_SZ" value="{76B4FCAC-BB29-11DB-96F1-005056C00008}" operationHint="replace" owner="true" />
      <registryValue name="FilterData" valueType="REG_BINARY" value="02000000000020000000000000000000" operationHint="replace" owner="true" />
    </registryKey>
    <registryKey keyName="HKEY_CLASSES_ROOT\CLSID\{4A56AF32-C21F-11DB-96FA-005056C00008}\Instance\PBDA PTFilter" owner="false">
      <registryValue name="FriendlyName" valueType="REG_SZ" value="PBDA PTFilter" operationHint="replace" owner="true" />
      <registryValue name="CLSID" valueType="REG_SZ" value="{89C2E132-C29B-11DB-96FA-005056C00008}" operationHint="replace" owner="true" />
      <registryValue name="FilterData" valueType="REG_BINARY" value="02000000000020000000000000000000" operationHint="replace" owner="true" />
    </registryKey>
    <registryKey keyName="HKEY_CLASSES_ROOT\CLSID\{DA4E3DA0-D07D-11d0-BD50-00A0C911CE86}\Instance\{4A56AF32-C21F-11DB-96FA-005056C00008}\" owner="false">
      <registryValue name="FriendlyName" valueType="REG_SZ" value="PBDA CP Filters" operationHint="replace" owner="true" />
      <registryValue name="CLSID" valueType="REG_SZ" value="{4A56AF32-C21F-11DB-96FA-005056C00008}" operationHint="replace" owner="true" />
      <registryValue name="Merit" valueType="REG_DWORD" value="0x00600000" operationHint="replace" owner="true" />
    </registryKey>
  </registryKeys>
  <trustInfo>
    <security>
      <accessControl>
        <securityDescriptorDefinitions>
          <securityDescriptorDefinition name="WRP_FILE_DEFAULT_SDDL" sddl="O:S-1-5-80-956008885-3418522649-1831038044-1853292631-2271478464G:S-1-5-80-956008885-3418522649-1831038044-1853292631-2271478464D:P(A;;FA;;;S-1-5-80-956008885-3418522649-1831038044-1853292631-2271478464)(A;;GRGX;;;BA)(A;;GRGX;;;SY)(A;;GRGX;;;BU)S:(AU;FASA;0x000D0116;;;WD)" operationHint="replace" />
          <securityDescriptorDefinition name="WRP_REGKEY_DEFAULT_SDDL" sddl="O:S-1-5-80-956008885-3418522649-1831038044-1853292631-2271478464G:S-1-5-80-956008885-3418522649-1831038044-1853292631-2271478464D:P(A;CI;GA;;;S-1-5-80-956008885-3418522649-1831038044-1853292631-2271478464)(A;CI;GR;;;SY)(A;CI;GR;;;BA)(A;CI;GR;;;BU)" operationHint="replace" />
        </securityDescriptorDefinitions>
      </accessControl>
    </security>
  </trustInfo>
  <localization>
    <resources culture="en-US">
      <stringTable>
        <string id="description2" value="Default SDDL for Windows Resource Protected file" />
        <string id="displayName0" value="Microsoft-Windows-CPFilters" />
        <string id="displayName1" value="WRP_FILE_DEFAULT_SDDL" />
      </stringTable>
    </resources>
  </localization>
</assembly>                                                                                                                                                                                                                                 o   d e   e s p e r a   a n t e s   d e l   c i e r r e   e n   x x x   s e g u n d o s . 
 a                               E l   i n t e r v a l o   v á l i d o   e s   d e   0   a   3 1 5 3 6 0 0 0 0   ( 1 0   a ñ o s ) ;   e l   v a l o r   p r e d e t e r m i n a d o   e s   3 0 . 
 R                               S i   e l   p e r í o d o   d e   t i e m p o   d e   e s p e r a   e s   s u p e r i o r   a   0 ,   e l   p a r á m e t r o   e s 
                                i m p l í c i t o . 
 J         / c   " c o m e n t a r i o "   C o m e n t a r i o   a c e r c a   d e   l a   r a z ó n   d e l   r e i n i c i o   o   a p a g a d o . 
 7                               S e   p e r m i t e n   5 1 2   c a r a c t e r e s   c o m o   m á x i m o . 
 l         / f                   F u e r z a   e l   c i e r r e   d e   l a s   a p l i c a c i o n e s   s i n   a d v e r t i r   p r e v i a m e n t e 
                               a   l o s   u s u a r i o s . 
 V                               E l   p a r á m e t r o   / f   e s   i m p l í c i t o   c u a n d o   s e   e s p e c i f i c a   u n   v a l o r   m a y o r   q u e   0 
 %                               p a r a   e l   p a r á m e t r o   / t . 
 @         / d   [ p | u : ] x x : y y     P r o p o r c i o n a   l a   r a z ó n   d e l   r e i n i c i o   o   c i e r r e . 
 F                               p   i n d i c a   q u e   e l   r e i n i c i o   o   e l   c i e r r e   e s t á   p l a n i f i c a d o . 
 C                               u   i n d i c a   q u e   l a   r a z ó n   e s t á   d e f i n i d a   p o r   e l   u s u a r i o . 
 O                               S i   n o   s e   e s p e c i f i c a   p   n i   u ,   e l   r e i n i c i o   o   e l   a p a g a d o   n o   e s t a r á n 
 PA                               p l a n e a d o s . 
 c                               x x   e s   e l   n ú m e r o   d e   r a z ó n   p r i n c i p a l   (