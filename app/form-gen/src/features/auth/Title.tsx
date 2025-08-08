'use client';

import { Space, Tabs, Typography } from 'antd';
import { useRouter, usePathname } from 'next/navigation';

const { Title, Text } = Typography;

const AuthTitle = () => {
  const router = useRouter();
  const pathname = usePathname();

  const mode = pathname.split('/')[2] || 'login'; // dynamic detection

  const items = [
    {
      key: 'login',
      label: 'Login',
    },
    {
      key: 'signup',
      label: 'Signup',
    },
  ];

  const handleTabChange = (key: string) => {
    router.replace(`${key}`); // Ensure correct path
  };

  return (
    <Space direction="vertical" align="center">
      <Title level={3}>{mode === 'signup' ? 'Signup' : 'Login'}</Title>
      <Text italic type="secondary">
        form-gen where you don't have to worry about form creation anymore
      </Text>
      <Tabs
        style={{ minWidth: '300px' }}
        size="large"
        direction="ltr"
        centered
        activeKey={mode}
        items={items}
        onChange={handleTabChange}
      />
    </Space>
  );
};

export default AuthTitle;
